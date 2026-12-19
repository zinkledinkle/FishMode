using Daybreak.Rendering.V1;
using FishMode.Common;
using FishMode.Content.KrillTree;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using Terraria.UI.Chat;

namespace FishMode.UI;

public class KrillTreeUISystem : ModSystem
{
    private UserInterface uInterface;
    private KrillTreeUI uiState;
    private GameTime _gameTime;
    private bool on = false;
    private bool initialized = false;
    public override void Load()
    {
        if (Main.dedServ) return;
        uInterface = new();
        uiState = new();
        uInterface.SetState(uiState);
    }
    public void Toggle(bool? value = null)
    {
        value ??= !on;
        if (value.Value)
        {
            if (!initialized)
            {
                uiState.Initialize(); initialized = true;
            }
            uiState.Initialize();
            uiState.Activate();
            KrillTreeUI.RecheckUnlocks();
            uInterface.SetState(uiState);
        }
        else
        {
            uiState.Deactivate();
            uInterface.SetState(null);
        }
        on = value.Value;
    }
    public override void UpdateUI(GameTime gameTime)
    {
        if (Main.mapFullscreen)
        {
            uiState.Deactivate();
            uInterface.SetState(null);
            return;
        }
        _gameTime = gameTime;
        uInterface.Update(gameTime);
        base.UpdateUI(gameTime);
    }
    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        var index = layers.FindIndex(l => l.Name == "Vanilla: Map / Minimap");
        if (index == -1) return;
        layers.Insert(index, new LegacyGameInterfaceLayer("KrillTree", () =>
        {
            uInterface.Draw(Main.spriteBatch, _gameTime);
            return true;
        }, InterfaceScaleType.UI));
    }
}
public class KrillTreeUI : UIState
{
    private static Player Player => Main.LocalPlayer;
    private static KrillTreePlayer? ModPlayer => Player.TryGetModPlayer<KrillTreePlayer>(out var plr) ? plr : null;
    private static KrillTree? PlayerTree => ModPlayer?.KrillTree;
    private static readonly RasterizerState ScissorRasterizer = new() { ScissorTestEnable = true };
    private static Rectangle ScissorRect => panel?.GetDimensions().ToRectangle() ?? Rectangle.Empty;
    private const float NodeBoundsPadding = 40f;
    private static SoundStyle UnlockKrill = new("FishMode/Assets/Sounds/UI/UnlockKrill", SoundType.Sound)
    {
        Volume = 0.65f,
        MaxInstances = 1,
        PitchVariance = 0.2f
    };
    private static SoundStyle Click = new("FishMode/Assets/Sounds/UI/Click", 4, SoundType.Sound)
    {
        Volume = 0.9f,
        MaxInstances = 1,
        PitchVariance = 0.15f
    };

    private static readonly List<KrillNode> nodes = [];
    internal static int HoveringNodeIndex = -1;
    internal static readonly Dictionary<int, Vector2> NodePositions = [];
    internal static List<InterfaceParticle> particles = [];
    internal static List<PointCountParticle> pointCountParticles = [];
    public static float Zoom { get; private set; } = 1f;
    private static float targetZoom = 1f;
    public static Vector2 Pan { get; private set; } = Vector2.Zero;
    private Vector2 oldMouse;
    private static UIPanel panel;
    private static UIPanel selected;
    private static KrillPointBar meter;
    internal static float hover = 0f;
    internal static string hoverName;
    internal static string hoverTooltip;
    internal static int hoverKrillID;
    internal static List<int> hoverCombos = [];
    internal static int hoverLevel;
    private readonly float[] equipScales = [1, 1, 1, 1, 1, 1];
    public static void RecheckUnlocks()
    {
        foreach (var node in nodes)
        {
            node.unlocked = PlayerTree.Unlocked.Contains(node.ID);
            node.activated = PlayerTree.activated.Contains(node.ID);
            if (node.unlocked) node.bubbleTimer = 0f; else node.bubbleTimer = 1f;
        }
    }
    public override void OnInitialize()
    {
        particles.Clear();
        NodePositions.Clear();
        nodes.Clear();
        RemoveAllChildren();
        if (PlayerTree == null) return;

        panel = new UIPanel();
        panel.LoadTextures();
        panel.Width.Set(0, 0.55f);
        panel.Height.Set(0, 0.7f);
        panel.HAlign = 0.5f;
        panel.VAlign = 0.5f;
        panel.OnLeftClick += LeftClick;
        panel.OnScrollWheel += ScrollWheel;

        Append(panel);

        selected = new UIPanel();
        selected.Width.Set(568, 0f);
        selected.Height.Set(142, 0f);
        selected.HAlign = 0.5f;
        selected.VAlign = 1f;
        selected.BackgroundColor = selected.BorderColor = Color.Transparent;
        panel.Append(selected);

        meter = new()
        {
            HAlign = 1f,
            VAlign = 0.5f,
        };
        meter.SnapValue(ModPlayer.KrillPoints);
        panel.Append(meter);

        foreach (var krill in KrillTree.Krills)
        {
            var node = new KrillNode(krill.Key, krill.Value.Position);
            NodePositions.Add(krill.Key, krill.Value.Position);

            if (PlayerTree.Unlocked.Contains(krill.Key))
                node.unlocked = true;
            if (PlayerTree.IsActivated(krill.Key))
                node.activated = true;
            if (node.unlocked) node.bubbleTimer = 0f;
            if (PlayerTree.CanUnlock(node.ID) && ModPlayer.KrillPoints >= KrillTree.Krills[node.ID].Level)
                node.canUnlock = true;

            nodes.Add(node);
        }
    }
    public override void OnDeactivate()
    {
        particles.Clear();
    }
    public override void Update(GameTime gameTime)
    {
        if (panel == null) return;

        var rect = panel.GetInnerDimensions().ToRectangle();
        if (Main.MouseScreen.Between(rect.TopLeft(), rect.BottomRight()))
        {
            Player.mouseInterface = true; 
            PlayerInput.LockVanillaMouseScroll("KrillTree");
        }

        if (Main.mouseLeft && HoveringNodeIndex == -1 && Player.mouseInterface)
        {
            Pan += (Main.MouseScreen - oldMouse) / Zoom;
            oldMouse = Main.MouseScreen;
        } else if (!Main.mouseLeft)
        {
            oldMouse = Main.MouseScreen;
        }

        meter.SetValue(ModPlayer.KrillPoints);
    }
    public static void ScrollWheel(UIScrollWheelEvent evt, UIElement _)
    {
        targetZoom += evt.ScrollWheelValue / 600f;
        targetZoom = MathF.Floor(targetZoom * 10) / 10;
        targetZoom = MathHelper.Clamp(targetZoom, 0.5f, 2f);
    }
    public static void LeftClick(UIMouseEvent evt, UIElement _)
    {
        ModPlayer.KrillPoints = 99999f;
        if (HoveringNodeIndex < 0) return;
        var node = nodes[HoveringNodeIndex];
        var level = KrillTree.Krills[node.ID].Level;
        if (node.unlocked)
        {
            PlayerTree.Toggle(node.ID);
            node.activated = PlayerTree.IsActivated(node.ID);
            foreach (var toDeactivate in nodes.Where(n => KrillTree.Krills[n.ID].Level == level && n.ID != node.ID))
                toDeactivate.activated = false;
            node.scale = 0.9f;
            SoundEngine.PlaySound(Click);
        }
        else if (PlayerTree.CanUnlock(node.ID) && ModPlayer.KrillPoints >= level)
        {
            pointCountParticles.Add(new((int)ModPlayer.KrillPoints));
            ModPlayer.KrillPoints -= level;
            PlayerTree.Unlock(node.ID);
            node.unlocked = true;
            node.bubbleTimer = 1f;
            node.bubbleScale = 0.7f;
            node.canUnlock = false;
            SoundEngine.PlaySound(UnlockKrill);
            foreach (var n in nodes)
                n.canUnlock = PlayerTree.CanUnlock(n.ID) && ModPlayer.KrillPoints >= KrillTree.Krills[n.ID].Level;

            for (int i = 0; i < Main.rand.Next(15,25); i++)
            {
                var p = new InterfaceParticle(Main.rand.Next(4), node.Position, Main.rand.NextVector2Circular(2f, 2f), Main.rand.NextFloat(0.4f, 1f), Main.rand.NextFloat(0.5f, 1f), Main.rand.NextFloat(-0.1f, 0.1f));
                particles.Add(p);
            }
        }
    }
    public override void Draw(SpriteBatch spriteBatch)
    {
        if (panel is null || meter is null || selected is null) return;
        HoveringNodeIndex = -1;
        float dt = (float)Main.gameTimeCache.ElapsedGameTime.TotalSeconds;

        DrawPanel(spriteBatch);
        DrawOcean(spriteBatch);

        var scope = spriteBatch.Scope();
        {
            spriteBatch.Begin();
            spriteBatch.rasterizerState = ScissorRasterizer;
            spriteBatch.GraphicsDevice.ScissorRectangle = ScissorRect;
            spriteBatch.samplerState = SamplerState.PointClamp;
            foreach (var node in nodes)
                node.DrawConnections(spriteBatch);
            foreach (var node in nodes)
                node.Draw(spriteBatch);

            DrawSelected(spriteBatch);
        }
        scope.Dispose();

        meter.Draw(spriteBatch);
        DrawParticles(spriteBatch, dt);
        DrawTooltip(spriteBatch);

        hover += (HoveringNodeIndex != -1 ? 10f : -10f) * (float)dt;
        hover = MathHelper.Clamp(hover, 0, 1);
        hoverCombos = [];
        Zoom = MathHelper.Lerp(Zoom, targetZoom, (float)dt * 10f);
        ClampPan();
    }
    private static void ClampPan()
    {
        if (panel == null) return;
        var dimensions = panel.GetInnerDimensions();
        const float minX = -1000;
        const float maxX = 1000;
        const float minY = -800;
        const float maxY = 800;
        float halfViewWidth = dimensions.Width / (2f * Zoom);
        float halfViewHeight = dimensions.Height / (2f * Zoom);

        float minPanX = maxX - minX <= 2f * halfViewWidth ? -(minX + maxX) / 2f : halfViewWidth - maxX;
        float maxPanX = maxX - minX <= 2f * halfViewWidth ? minPanX : -minX - halfViewWidth;
        float minPanY = maxY - minY <= 2f * halfViewHeight ? -(minY + maxY) / 2f : halfViewHeight - maxY;
        float maxPanY = maxY - minY <= 2f * halfViewHeight ? minPanY : -minY - halfViewHeight;

        Pan = new Vector2(MathHelper.Clamp(Pan.X, minPanX, maxPanX), MathHelper.Clamp(Pan.Y, minPanY, maxPanY));
    }
    private static void DrawPanel(SpriteBatch spriteBatch)
    {
        if (panel == null) return;
        if (panel._borderTexture == null) return;
        if (panel._backgroundTexture == null) return;
        panel?.DrawPanel(spriteBatch, panel._borderTexture.Value, panel.BorderColor);
        panel?.DrawPanel(spriteBatch, panel._backgroundTexture.Value, panel.BackgroundColor);
    }
    private static void DrawParticles(SpriteBatch spriteBatch, float dt)
    {
        var scope = spriteBatch.Scope();
        {
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default, ScissorRasterizer, null, Main.UIScaleMatrix);
            spriteBatch.GraphicsDevice.ScissorRectangle = ScissorRect;
            for (int i = particles.Count - 1; i >= 0; i--)
            {
                var particle = particles[i];
                particle.Update((float)dt * 60f);
                particle.Draw(spriteBatch, Pan, Zoom);
                if (particle.Scale <= 0f || particle.Alpha <= 0f)
                    particles.RemoveAt(i);
                else
                    particles[i] = particle;
            }
            for (int i = pointCountParticles.Count - 1; i >= 0; i--)
            {
                var particle = pointCountParticles[i];
                particle.Update((float)dt * 60f);
                if (particle.alpha <= 0f)
                    pointCountParticles.RemoveAt(i);
                else
                    pointCountParticles[i] = particle;
            }
            foreach (var p in pointCountParticles) p.Draw(meter.GetDimensions().ToRectangle().Bottom() + new Vector2(0, 50), spriteBatch);
        }
        scope.Dispose();
    }
    private void DrawSelected(SpriteBatch spriteBatch)
    {
        if (selected == null)
            return;
        var rect = selected.GetDimensions().ToRectangle();
        var selectedTexture = Assets.Textures.UI.Selected.Asset.Value;
        var shadow = Assets.Textures.UI.Selected_shadow.Asset.Value;
        var line = Assets.Textures.UI.Line.Asset.Value;
        var comboBorder = Assets.Textures.UI.CombinationBorder.Asset.Value;
        Vector2 comboBorderOrigin = comboBorder.Size() / 2f;

        float barRot = MathF.Sin((float)Main.timeForVisualEffects * 0.02f) * 0.015f;
        float yOff = MathF.Sin((float)Main.timeForVisualEffects * 0.016f) * 4f;
        var barPos = rect.Center();
        barPos.Y += yOff;
        rect.Y += (int)yOff;

        spriteBatch.Draw(shadow, barPos, null, Color.White, barRot, shadow.Size()/2f, 1f, SpriteEffects.None, 0f);
        spriteBatch.Draw(selectedTexture, barPos, null, Color.White, barRot, rect.Size()/2f, 1f, SpriteEffects.None, 0f);

        Vector2 firstSlot = new Vector2(87f, 58f) + rect.TopLeft().RotatedBy(barRot, rect.Center());
        Vector2 slotOffset = Vector2.UnitX.RotatedBy(barRot) * 103f;

        int flipComboConnections = 1;
        float height = 30f;
        for(int i = 0; i < 5; i++)
        {
            var pos = firstSlot + slotOffset * i;
            int krillID = PlayerTree.activated[i];
            if (krillID == -1) continue;
            var krill = KrillTree.Krills[krillID];

            List<int> combinationIndices = [];
            if (krill.Combinations.Count == 0) continue;
            for (int j = 0; j < 5; j++)
                if (krill.Combinations.Contains(PlayerTree.activated[j]))
                    combinationIndices.Add(j);
            if (Main.MouseScreen.DistanceSQ(pos) < 400f) hoverCombos = [.. combinationIndices.Select(i => PlayerTree.activated[i])];

            foreach(var combination in combinationIndices)
            {
                if (combination > i) continue;
                var otherPos = firstSlot + slotOffset * combination;
                float dist = otherPos.Distance(pos);
                Vector2 center = (otherPos + pos) / 2f;
                int arcResolution = (int)(dist / 10f);
                List<Vector2> arcPoints = [];
                for(int j = 0; j < arcResolution; j++)
                {
                    float t = j / (float)arcResolution;
                    float sin = (float)Math.Sin(t * MathF.PI);
                    float cos = (float)Math.Cos(t * MathF.PI) * 0.5f + 0.5f;
                    Vector2 arcPos = Vector2.Lerp(pos, otherPos, cos) - Vector2.UnitY * sin * height * flipComboConnections;
                    arcPoints.Add(arcPos);
                }
                spriteBatch.DrawLineFromPoints(line, arcPoints, 8f);

                int borderThings = 8;
                for(int j = 0; j < borderThings; j++)
                {
                    float angle = j / (float)borderThings * MathF.Tau + (float)(Main.timeForVisualEffects / 240f);
                    float borderDist = 40f;
                    borderDist += (float)Math.Sin(Main.timeForVisualEffects / 120f) * 4f;
                    Vector2 off = new Vector2(0, -borderDist).RotatedBy(angle);
                    spriteBatch.Draw(comboBorder, pos + off, null, Color.White, angle, comboBorderOrigin, 0.75f, SpriteEffects.None, 0f);
                    spriteBatch.Draw(comboBorder, otherPos + off, null, Color.White, angle, comboBorderOrigin, 0.75f, SpriteEffects.None, 0f);
                }
                flipComboConnections = -flipComboConnections;
                height += 20f;
            }
        }
        for (int i = 0; i < 5; i++)
        {
            var pos = firstSlot + slotOffset * i;
            int krillID = PlayerTree.activated[i];
            if (krillID == -1) continue;
            var krill = KrillTree.Krills[krillID];

            bool hovering = Main.MouseScreen.DistanceSQ(pos) < 400f;
            float targetScale = hovering ? 1.2f : 1f;
            equipScales[i] = MathHelper.Lerp(equipScales[i], targetScale, (float)Main.gameTimeCache.ElapsedGameTime.TotalSeconds * 20f);

            if (hovering)
            {
                hoverName = krill.DisplayName.Value;
                hoverTooltip = KrillTree.AtGameStageForKrill(krill.Level) ? krill.Tooltip.Value : ModImpl.Instance.GetLocalization($"UI.{krill.Level}StarLocked").Value;
                hoverLevel = krill.Level;
                HoveringNodeIndex = -10 + i;
            }

            var texture = krill.TextureValue;

            float offsetForSine = krillID;
            float bob = (float)Math.Sin(Main.timeForVisualEffects / 60f + offsetForSine) * 2f;
            Vector2 krillOffset = new(0, bob);

            float rot = (float)Math.Sin(Main.timeForVisualEffects / 60f + offsetForSine) * 0.1f;
            var scale = equipScales[i] * 2;
            const int shadowDirections = 5;
            for (int j = 0; j < shadowDirections; j++)
            {
                var shadowOffset = ((j / (float)shadowDirections * MathF.Tau) + ((float)Main.timeForVisualEffects * 0.01f)).ToRotationVector2() * 3f;
                spriteBatch.Draw(texture, pos + krillOffset + shadowOffset, null, Color.Black * (1 / (float)shadowDirections), rot, texture.Size() / 2f, scale * 1.1f, SpriteEffects.None, 0f);
            }
            spriteBatch.Draw(texture, pos + krillOffset, null, Color.White, rot, texture.Size() / 2f, scale, SpriteEffects.None, 0f);
        }
    }
    private static void DrawTooltip(SpriteBatch spriteBatch)
    {
        var scope = spriteBatch.Scope();
        {
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.Default, ScissorRasterizer, null, Main.UIScaleMatrix);
            spriteBatch.GraphicsDevice.ScissorRectangle = ScissorRect;
            if (hover == 0f || string.IsNullOrEmpty(hoverName) || string.IsNullOrEmpty(hoverTooltip)) return;

            Color color = hoverLevel switch
            {
                1 => Color.White,
                2 => Color.LightGreen,
                3 => Color.Cyan,
                4 => Color.Orange,
                5 => Color.Red,
                _ => Main.DiscoColor,
            };

            var pos = Main.MouseScreen;
            pos.Y -= 5;
            pos.X += 40;
            float eased = MathF.Pow(hover, 0.5f);
            var font = FontAssets.DeathText.Value;
            var font2 = FontAssets.MouseText.Value;

            float titleScale = 0.6f;
            float tooltipScale = 1f;
            int textLength = (int)(font.MeasureString(hoverName).X * titleScale); //add space for stars
            int paddedLengthForStars = textLength + 250;
            textLength = Math.Max(textLength, 200);

            var leftEdge = new Rectangle(0, 0, 10, 20);
            var rightEdge = new Rectangle(12, 0, 10, 20);
            var middle = new Rectangle(10, 0, 2, 20);

            var rect = new Rectangle((int)pos.X + leftEdge.Width, (int)pos.Y, (int)((paddedLengthForStars - leftEdge.Width) * eased), leftEdge.Height);

            var bar = Assets.Textures.UI.TitleBar.Asset.Value;
            var gradient = Assets.Textures.UI.Gradient.Asset.Value;
            int gradientHeight = 150 + (KrillTree.AtGameStageForKrill(hoverLevel) ? hoverCombos.Count : 0) * 100;

            var gradientRect = rect;
            gradientRect.Y += leftEdge.Height;
            gradientRect.X -= leftEdge.Width;
            gradientRect.Width += leftEdge.Width;
            gradientRect.Height = gradientHeight;

            if (gradientRect.Bottom > ScissorRect.Bottom)
            {
                rect.Y -= (gradientRect.Bottom - ScissorRect.Bottom);
                pos.Y -= (gradientRect.Bottom - ScissorRect.Bottom);
                gradientRect.Y -= (gradientRect.Bottom - ScissorRect.Bottom);
            }
            if (gradientRect.Right > ScissorRect.Right)
            {
                rect.X -= (gradientRect.Right - ScissorRect.Right);
                pos.X -= (gradientRect.Right - ScissorRect.Right);
                gradientRect.X -= (gradientRect.Right - ScissorRect.Right);
            }

            spriteBatch.Draw(gradient, gradientRect, null, Color.White);

            spriteBatch.Draw(bar, pos, leftEdge, Color.White);
            spriteBatch.Draw(bar, rect, middle, Color.White);
            spriteBatch.Draw(bar, pos + Vector2.UnitX * (rect.Width + rightEdge.Width), rightEdge, Color.White);

            spriteBatch.End();
            var matrix = Main.UIScaleMatrix;
            const float minSkew = -0.1f;
            const float maxSkew = -0.2f;
            var skew = MathHelper.Lerp(minSkew, maxSkew, MathF.Sin((float)Main.timeForVisualEffects / 60f) * 0.5f + 0.5f);
            matrix.M21 = skew;
            var invMatrix = Matrix.Invert(matrix);
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.AnisotropicClamp, DepthStencilState.Default, ScissorRasterizer, null, matrix);
            spriteBatch.GraphicsDevice.ScissorRectangle = ScissorRect;

            var untransformedTextPos = pos + new Vector2(15, 25);
            var textPos = Vector2.Transform(untransformedTextPos, invMatrix);
            textPos.X -= (skew - minSkew) * 20;
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, font, hoverName, textPos, Color.Black * eased, color * eased, 0f, Vector2.Zero, Vector2.One * titleScale);

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.Default, ScissorRasterizer, null, Main.UIScaleMatrix);
            spriteBatch.GraphicsDevice.ScissorRectangle = ScissorRect;

            string tooltip = font.CreateWrappedText(hoverTooltip, textLength / tooltipScale * 3.5f, Language.ActiveCulture.CultureInfo);
            var tooltipPos = untransformedTextPos + new Vector2(-8, 40);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, font2, tooltip, tooltipPos, Color.White * eased, Color.Black * eased, 0f, Vector2.Zero, Vector2.One * tooltipScale);

            if (hoverCombos.Count > 0 && KrillTree.AtGameStageForKrill(hoverLevel))
            {
                var combinesWithPos = tooltipPos + Vector2.UnitY * (font2.MeasureString(tooltip).Y + 16f);
                var combinesWithText = ModImpl.Instance.GetLocalization("UI.CombinesWithText").Value;
                ChatManager.DrawColorCodedStringWithShadow(spriteBatch, font2, combinesWithText, combinesWithPos, Color.Gray * eased, Color.Black * eased, 0f, Vector2.Zero, Vector2.One * tooltipScale);

                var comboPos = combinesWithPos + Vector2.UnitX * (font2.MeasureString(combinesWithText).X + 16f);
                for (int i = 0; i < hoverCombos.Count; i++)
                {
                    var type = HoveringNodeIndex >= 0 ? HoveringNodeIndex : ModPlayer.KrillTree.activated[HoveringNodeIndex + 10];
                    var comboType = KrillTree.Krills[hoverCombos[i]];
                    var comboText = comboType.DisplayName + ": ";
                    var (highest, lowest) = hoverLevel > comboType.Level ? (type, hoverCombos[i]) : (hoverCombos[i], type);
                    var comboTooltip = KrillTree.Krills[highest].GetLocalization($"Combine_{KrillTree.Krills[lowest].DisplayName}").Value;
                    var comboColor = comboType.Level switch
                    {
                        1 => Color.White,
                        2 => Color.LightGreen,
                        3 => Color.Cyan,
                        4 => Color.Orange,
                        _ => Color.Red
                    };
                    comboText += comboTooltip;
                    comboText = font2.CreateWrappedText(comboText, paddedLengthForStars * 0.55f, Language.ActiveCulture.CultureInfo);
                    ChatManager.DrawColorCodedStringWithShadow(spriteBatch, font2, comboText, comboPos, comboColor * eased, Color.Black * eased, 0f, Vector2.Zero, Vector2.One * tooltipScale);
                    comboPos.Y += font2.MeasureString(comboText).Y;
                }
            }

            List<Vector2> starPositions = hoverLevel switch
            {
                1 => [Vector2.Zero],
                2 => [new(-20, 0), new(20, 0)],
                3 => [new(-20, -10), new(0, 10), new(20, -10)],
                4 => [new(-20, -5), new(20, -5), new(-20, 25), new(20, 25)],
                5 => [new(-40, -5), new(0, -5), new(40, -5), new(-20, 20), new(20, 20)],
                _ => [
                    new Vector2(0, -25).RotatedBy(Main.timeForVisualEffects * 0.03f) + Vector2.UnitY * 10f,
                    new Vector2(0, -25).RotatedBy(Main.timeForVisualEffects * 0.03f + MathHelper.Pi / 3f)+ Vector2.UnitY * 10f,
                    new Vector2(0, -25).RotatedBy(Main.timeForVisualEffects * 0.03f + MathHelper.Pi / 3f * 2)+ Vector2.UnitY * 10f,
                    new Vector2(0, 25).RotatedBy(Main.timeForVisualEffects * 0.03f)+ Vector2.UnitY * 10f,
                    new Vector2(0, 25).RotatedBy(Main.timeForVisualEffects * 0.03f + MathHelper.Pi / 3f)+ Vector2.UnitY * 10f,
                    new Vector2(0, 25).RotatedBy(Main.timeForVisualEffects * 0.03f + MathHelper.Pi / 3f * 2)+ Vector2.UnitY * 10f,
                ]
            };
            var basePos = pos + new Vector2(paddedLengthForStars - 60, 45);
            var star = Assets.Textures.UI.Star.Asset.Value;
            var glow = Assets.Textures.UI.Glow.Asset.Value;
            var storig = star.Size() / 2f;
            var glorig = glow.Size() / 2f;
            float time = (float)Main.timeForVisualEffects / 60f;
            foreach (var offset in starPositions)
            {
                var starpos = basePos + offset;
                float rot;
                Vector2 bob;
                if (hoverLevel < 6)
                {
                    rot = MathF.Sin(time * 3.2f + offset.Y + offset.X) * 0.1f;
                    bob = Vector2.UnitY * MathF.Sin(time * 2.6f + offset.Y + offset.X) * 2f;
                } else
                {
                    rot = offset.ToRotation() + MathHelper.PiOver2;
                    bob = Vector2.Normalize(offset) * MathF.Sin(time * 2.6f) * 2f;
                }
                starpos += bob;
                float alpha = Math.Max(0, eased * 3 - 2);
                spriteBatch.Draw(glow, starpos, null, color with { A = 0 } * alpha * (hoverLevel * 0.16f), rot, glorig, 0.12f, SpriteEffects.None, 0f);
                spriteBatch.Draw(star, starpos, null, color * alpha, rot, storig, 1f, SpriteEffects.None, 0f);
            }
        }
        scope.Dispose();
    }
    private static void DrawOcean(SpriteBatch spriteBatch)
    {
        var shaderAsset = Assets.Effects.UIOceanShader.Asset;
        shaderAsset.Wait();
        var shader = shaderAsset.Value;
        var scope = spriteBatch.Scope();
        {
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.Default, ScissorRasterizer, shader, Main.UIScaleMatrix);
            spriteBatch.GraphicsDevice.ScissorRectangle = ScissorRect;

            var rect = panel.GetInnerDimensions().ToRectangle();

            var pixel = TextureAssets.MagicPixel.Value;
            var perlin = Assets.Textures.Noise.Perlin.Asset.Value;
            var vein = Assets.Textures.Noise.Vein.Asset.Value;

            var color = new Color(0.15f, 0.05f, 0.6f);

            spriteBatch.graphicsDevice.Textures[1] = vein;
            spriteBatch.graphicsDevice.Textures[2] = perlin;
            spriteBatch.graphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;
            spriteBatch.graphicsDevice.SamplerStates[2] = SamplerState.LinearWrap;
            shader.Parameters["uTime"].SetValue((float)Main.timeForVisualEffects / 60f);
            shader.Parameters["uSize"].SetValue(rect.Size());
            shader.Parameters["uVeinSize"].SetValue(vein.Size());
            shader.Parameters["uPerlinSize"].SetValue(perlin.Size());
            shader.Parameters["uZoom"].SetValue(Zoom);
            shader.Parameters["uPosition"].SetValue(Pan / rect.Size());
            shader.CurrentTechnique.Passes[0].Apply();

            spriteBatch.Draw(pixel, rect, null, color);
        }
        scope.Dispose();
    }
}

public class KrillNode(int id, Vector2 position)
{
    public int ID { get; } = id;
    public float scale = 1f;
    public bool activated = false;
    public bool unlocked = false;
    public bool canUnlock = false;
    public float bubbleTimer = 1f;
    public float bubbleScale = 1f;
    private float glowAlpha = 0f;
    public Vector2 Position { get; } = position;
    public void DrawConnections(SpriteBatch spriteBatch)
    {
        float zoom = KrillTreeUI.Zoom;
        Vector2 pan = KrillTreeUI.Pan;
        Vector2 pos = (Position + pan) * zoom;
        Vector2 center = Main.ScreenSize.ToVector2() / 2f;
        foreach (var unlockID in KrillTree.Krills[ID].Unlocks)
        {
            var line = Assets.Textures.UI.Line.Asset.Value;
            var arrow = Assets.Textures.UI.Line_arrow.Asset.Value;

            Vector2 otherPos = (KrillTreeUI.NodePositions[unlockID] + pan) * zoom;
            float distance = otherPos.Distance(pos);
            Vector2 midPoint = (otherPos + pos) / 2f;
            float lineRot = (otherPos - pos).ToRotation() + MathHelper.PiOver2;

            var krillTree = Main.LocalPlayer.GetModPlayer<KrillTreePlayer>().KrillTree;
            if (unlocked && krillTree.CanUnlock(unlockID))
            {
                float alpha = MathF.Sin((float)Main.timeForVisualEffects / MathHelper.TwoPi / 2f) * 0.25f + 0.75f;

                float distanceBetweenArrows = 20f * zoom;
                int numberOfArrows = Math.Max(1, (int)Math.Floor(distance / distanceBetweenArrows));
                float ticksToCycleArrows = 20f;
                float spacingNormalized = 1f / numberOfArrows;
                float speedPerTick = spacingNormalized / ticksToCycleArrows;
                float tick = (float)Main.timeForVisualEffects;
                float offset = (tick * speedPerTick) % 1f;
                for (int i = 0; i < numberOfArrows; i++)
                {
                    float p = (i * spacingNormalized + offset) % 1f;
                    Vector2 arrowPos = Vector2.Lerp(pos, otherPos, p);
                    spriteBatch.Draw(arrow, arrowPos + center, null, Color.White * alpha, lineRot, arrow.Size() / 2f, zoom, SpriteEffects.None, 0f);
                }
            }

            float dim = unlocked ? 1f : 0.5f;
            spriteBatch.Draw(line, midPoint + center, null, Color.White * dim, lineRot, line.Size() / 2f, new Vector2(zoom, distance), SpriteEffects.None, 0f);
        }
    }
    public void Draw(SpriteBatch spriteBatch)
    {
        var krill = KrillTree.Krills[ID];
        var texture = krill.TextureValue;
        var frame = Assets.Textures.UI.KrillFrame.Asset.Value;
        var highlight = Assets.Textures.UI.KrillHighlight.Asset.Value;
        var bubble = Assets.Textures.UI.bubl.Asset.Value;
        var glow = Assets.Textures.UI.Glow.Asset.Value;
        var shadow = Assets.Textures.UI.Shadow.Asset.Value;

        bool hovering = false;
        float zoom = KrillTreeUI.Zoom;
        Vector2 pan = KrillTreeUI.Pan;
        Vector2 pos = Position + pan;
        Vector2 center = Main.ScreenSize.ToVector2() / 2f;
        pos *= zoom;
        float distSq = Main.MouseScreen.DistanceSQ(pos +center);
        float radius = 20f * zoom;
        if (distSq < radius*radius)
        {
            KrillTreeUI.HoveringNodeIndex = ID;
            KrillTreeUI.hoverName = krill.DisplayName.Value;
            KrillTreeUI.hoverTooltip = KrillTree.AtGameStageForKrill(krill.Level) ? krill.Tooltip.Value : ModImpl.Instance.GetLocalization($"UI.{krill.Level}StarLocked").Value;
            KrillTreeUI.hoverLevel = krill.Level;
            KrillTreeUI.hoverCombos.AddRange(krill.Combinations);
            hovering = true;
        }

        var dt = (float)Main.gameTimeCache.ElapsedGameTime.TotalSeconds;
        scale = MathHelper.Lerp(scale, hovering ? 1.2f : 1f, dt * 20f);
        bubbleScale = MathHelper.Lerp(bubbleScale, 1f, dt * 15f);

        var krillOrig = texture.Size() / 2f;
        var frameOrig = frame.Size() / 2f;
        var glowOrig = glow.Size() / 2f;
        var highlightOrig = highlight.Size() / 2f;
        var bubbleOrig = bubble.Size() / 2f;

        float offsetForSine = ID;

        float bob = (float)Math.Sin(Main.timeForVisualEffects / 60f + offsetForSine) * 2f;
        float bob2 = (float)Math.Sin(Main.timeForVisualEffects / 40f + 5f + offsetForSine) * 2f;
        Vector2 bubbleOffset = new(bob, bob2);
        Vector2 krillOffset = new(0, bob);

        float rot = (float)Math.Sin(Main.timeForVisualEffects / 60f + offsetForSine) * 0.1f;

        pos += center;

        glowAlpha = MathHelper.Lerp(glowAlpha, canUnlock ? 1f : 0f, dt * 2f);
        float actualGlowAlphaLol = glowAlpha * (MathF.Sin(dt * 10) * 0.25f + 0.75f);

        spriteBatch.Draw(shadow, pos, null, Color.Black * (1 - glowAlpha), 0f, glowOrig, 0.3f * zoom, SpriteEffects.None, 0f);
        if (glowAlpha > 0.01f)
        {
            spriteBatch.blendState = BlendState.Additive;
            spriteBatch.Draw(glow, pos, null, Color.LightCyan * actualGlowAlphaLol, 0f, glowOrig, 0.3f * zoom, SpriteEffects.None, 0f);
            spriteBatch.blendState = BlendState.AlphaBlend;
        }
        spriteBatch.Draw(frame, pos, null, Color.White, 0f, frameOrig, (scale * 0.5f + 0.5f) * zoom, SpriteEffects.None, 0f);
        spriteBatch.Draw(texture, pos + krillOffset * zoom, null, Color.White, rot, krillOrig, scale * zoom, SpriteEffects.None, 0f);
        if (activated) spriteBatch.Draw(highlight, pos, null, Color.White, 0f, highlightOrig, (scale * 0.5f + 0.5f) * zoom, SpriteEffects.None, 0f);
        if (unlocked) bubbleTimer = Math.Max(bubbleTimer - dt * 60f / 30f, 0f);
        if (!unlocked || bubbleTimer > 0f)
        {
            float pow = MathF.Pow(bubbleTimer, 3f);
            spriteBatch.Draw(bubble, pos + bubbleOffset * zoom, null, Color.White with { A = 0 } * pow, -rot + (bubbleScale * 10 - 10), bubbleOrig, (1 + (1 - pow)) * scale * bubbleScale * zoom, SpriteEffects.None, 0f);
        }
    }
}
