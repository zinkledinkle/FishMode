using Daybreak.Rendering.V1;
using FishMode.Common;
using FishMode.Core.Physics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FishMode.Common.Rendering;

public class PlayerFishDrawer : ILoadable
{
    private static BasicEffect effect;
    public void Load(Mod mod)
    {
        if (Main.dedServ) return;
        Main.QueueMainThreadAction(() =>
        {
            effect = new(Main.graphics.GraphicsDevice)
            {
                VertexColorEnabled = true,
                TextureEnabled = true
            };
        });
        On_Main.DrawPlayers_AfterProjectiles += Draw;
    }

    private void Draw(On_Main.orig_DrawPlayers_AfterProjectiles orig, Main self)
    {
        orig(self);
        BuildPlayerMeshes();

        if (vertices.Count == 0) return;

        effect.Projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1f, 1f);
        effect.World = Matrix.CreateTranslation(new Vector3(-Main.screenPosition, 0f));
        effect.View = Main.GameViewMatrix.TransformationMatrix;

        var gd = Main.graphics.GraphicsDevice;
        effect.Texture = PlayerRenderTarget.Target;
        effect.TextureEnabled = true;
        effect.CurrentTechnique.Passes[0].Apply();

        gd.DrawUserPrimitives(PrimitiveType.TriangleStrip, [.. vertices], 0, vertices.Count - 2);

        if (!FishModeConfig.Instance.DebugDraw) return;
        using var scope = Main.spriteBatch.Scope();
        Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
        foreach(var p in Main.ActivePlayers)
        {
            foreach(var particle in p.GetModPlayer<FishPlayer>().Body.particles)
            {
                var t = Assets.Textures.UI.Circle.Asset.Value;
                Main.spriteBatch.Draw(t, particle.Position - Main.screenPosition, null, Color.White * 0.2f, 0f, t.Size() / 2f, particle.Radius / t.Size().X * 2f, SpriteEffects.None, 0f);
            }
        }
    }

    public void Unload() { }

    private static List<VertexPositionColorTexture> vertices = [];
    public static float TopVisualExtension { get; set; } = 20f;
    public static float BottomVisualExtension { get; set; } = 0f;

    private static Color FromVec3(Vector3 v) => new(v.X, v.Y, v.Z, 1f);
    private static void BuildPlayerMeshes()
    {
        vertices = [];

        foreach (var player in Main.ActivePlayers)
        {
            var fplr = player.GetModPlayer<FishPlayer>();
            var particles = fplr.Body.particles;
            int count = particles.Count;
            if (count == 0) continue;

            var source = PlayerRenderTarget.GetPlayerSource(player.whoAmI);
            var uvLeft = source.X / (float)PlayerRenderTarget.Target.Width;
            var uvRight = source.Right / (float)PlayerRenderTarget.Target.Width;
            const float startY = 0.26f;
            const float endY = 0.74f;
            const float widthMultiplier = 3.2f;

            var globalColor = Lighting.GetSubLight(player.Center);

            var t = new Vector2[count - 1];
            var n = new Vector2[count - 1];

            for (int i = 0; i < count - 1; i++)
            {
                t[i] = Vector2.Normalize(particles[i + 1].Position - particles[i].Position);
                n[i] = new(-t[i].Y, t[i].X);
            }

            if (count < 2) continue;

            List<Vector2> pos = [particles[0].Position - t[0] * particles[0].Radius];

            for (int i = 1; i < count; i++)
                pos.Add((particles[i - 1].Position + particles[i].Position) * 0.5f);

            pos.Add(particles[^1].Position + t[^1] * particles[^1].Radius);

            float bodyLength = 0f;
            for (int i = 1; i < pos.Count; i++)
                bodyLength += Vector2.Distance(pos[i - 1], pos[i]);

            float topExtension = MathF.Max(TopVisualExtension, 0f);
            float bottomExtension = MathF.Max(BottomVisualExtension, 0f);
            pos.Insert(0, pos[0] - t[0] * topExtension);
            pos.Add(pos[^1] + t[^1] * bottomExtension);

            float uvExtensionPixels = bodyLength > 0f ? (endY - startY) / bodyLength : 0f;
            float topExtensionUv = topExtension * uvExtensionPixels;
            float bottomExtensionUv = bottomExtension * uvExtensionPixels;

            for (int i = 0; i < pos.Count; i++)
            {
                var p = pos[i];
                var normal = i switch
                {
                    0 or 1 => n[0],
                    _ when i >= pos.Count - 2 => n[^1],
                    _ => n[i - 2]
                };
                var particleIndex = Math.Clamp(i - 2, 0, count - 1);
                var radius = particles[particleIndex].Radius * widthMultiplier;
                var left = p + normal * radius;
                var right = p - normal * radius;

                var colorL = FishModeConfig.Instance!.AccuratePlayerLighting ? Lighting.GetSubLight(left) : globalColor;
                var colorR = FishModeConfig.Instance!.AccuratePlayerLighting ? Lighting.GetSubLight(right) : globalColor;

                float uvY = i switch
                {
                    0 => MathF.Max(0f, startY - topExtensionUv),
                    1 => startY,
                    _ when i == pos.Count - 2 => endY,
                    _ when i == pos.Count - 1 => MathF.Min(1f, endY + bottomExtensionUv),
                    _ => MathHelper.Lerp(startY, endY, (float)(i - 1) / count)
                };

                vertices.Add(new(left.ToVector3(), FromVec3(colorL), new(uvLeft, uvY)));
                vertices.Add(new(right.ToVector3(), FromVec3(colorR), new(uvRight, uvY)));
            }
        }
    }
}
