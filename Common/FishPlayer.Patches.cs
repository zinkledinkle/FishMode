using Daybreak.MonoMod.V1;
using Microsoft.Xna.Framework;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using System;
using System.Linq;
using System.Reflection;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

namespace FishMode.Common;

public partial class FishPlayer : ModPlayer
{
    private float startSwingRot = 0f;
    public bool controlDownRelease;
    public override void Load()
    {
        On_Player.Teleport += static (orig, self, pos, style, extraInfo) =>
        {
            Main.SetCameraLerp(1f, 0);
            orig(self, pos, style, extraInfo);
            var body = self.GetModPlayer<FishPlayer>().Body;
            if (body == null) return;
            body.Teleport(pos);
            foreach (var p in body.particles)
            {
                p.Velocity = Vector2.Zero;
            }
        };
        On_Player.Spawn += static (orig, self, context) =>
        {
            Main.SetCameraLerp(1f, 0);
            orig(self, context);
            var body = self.GetModPlayer<FishPlayer>().Body;
            if (body == null) return;
            body.Teleport(self.Center);
            foreach (var p in body.particles)
            {
                p.Velocity = Vector2.Zero;
            }
        };
        On_Player.AddBuff += static (orig, self, type, time, fromnet) =>
        {
            if (type == BuffID.Shimmer) return;
            orig(self, type, time, fromnet);
        };
        On_Player.Update += static (orig, self, i) =>
        {
            self.GetModPlayer<FishPlayer>().controlDownRelease = !self.controlDown;
            self.statLife = 99999;
            var fplr = self.GetModPlayer<FishPlayer>();
            if (!fplr.disable)
                if (fplr.Body.Submerged || fplr.Body.Grounded) self.wingTime = self.wingTimeMax;
            orig(self, i);
        };
        On_Player.StopExtraJumpInProgress += static (orig, self) => { if (self.GetModPlayer<FishPlayer>().disable) orig(self); };
        On_Player.WingMovement += static (orig, self) =>
        {
            var stats = self.GetWingStats(self.wingsLogic);
            var horizontalSpeed = Math.Max(stats.AccRunSpeedOverride, self.accRunSpeed);
            var upAccel = 1f;
            float _ = 0f;
            ItemLoader.VerticalWingSpeeds(self, ref _, ref upAccel, ref _, ref upAccel, ref _);
            upAccel *= 5;

            float angleMod = MathHelper.WrapAngle(self.GetModPlayer<FishPlayer>().lookDir.ToRotation() + MathHelper.PiOver2);
            angleMod = MathHelper.Clamp(angleMod, -MathHelper.PiOver2, MathHelper.PiOver2);
            var dir = -Vector2.UnitY.RotatedBy(angleMod);
            dir.X *= 0.1f * horizontalSpeed;
            if (self.GetModPlayer<FishPlayer>().Body.Submerged) return;
            self.GetModPlayer<FishPlayer>().Body.Propel(upAccel, dir, 0.9f, false);
            self.wingTime--;
        };
        On_Player.HorizontalMovement += static (orig, self) => { if (self.GetModPlayer<FishPlayer>().disable) orig(self); };
        On_Player.JumpMovement += static (orig, self) => 
        { 
            if (self.GetModPlayer<FishPlayer>().disable) 
                orig(self); 
            else if (self.controlDash && self.releaseDash && !self.blockExtraJumps) 
                ExtraJumpLoader.ProcessJumps(self);
        };
        On_Player.DryCollision += (orig, self, fallthrough, ignorePlats) => { if (self.GetModPlayer<FishPlayer>().disable) orig(self, fallthrough, ignorePlats); };
        On_Player.CheckDrowning += DrownOverride;

        IL_DoorOpeningHelper.GetPlayerInfoForOpeningDoor += (il) =>
        {
            var c = new ILCursor(il);
            c.GotoNext(i => i.MatchRet());
            c.Index--;
            c.EmitLdloca(10);
            c.EmitLdarg1();
            c.EmitDelegate((ref DoorOpeningHelper.PlayerInfoForOpeningDoors info, Player player) =>
            {
                info.hitboxToOpenDoor = PlayerRect(player);
            });
        };
        IL_DoorOpeningHelper.GetPlayerInfoForClosingDoor += (il) =>
        {
            var c = new ILCursor(il);
            c.GotoNext(i => i.MatchRet());
            c.Index--;
            c.EmitLdloca(0);
            c.EmitLdarg1();
            c.EmitDelegate((ref DoorOpeningHelper.PlayerInfoForClosingDoors info, Player player) =>
            {
                info.hitboxToNotCloseDoor = PlayerRect(player);
            });
        };
        IL_Player.Update += UpdateStuff;
        IL_Player.ApplyTouchDamage += SuffocateFix;
        IL_Player.Update_NPCCollision += NPCColliision;
        IL_Player.ItemCheck_ApplyUseStyle_Inner += UsestyleFix;
        IL_Projectile.HurtPlayer += ProjectileCollision;
    }

    private static Rectangle PlayerRect(Player player)
    {
        var body = player.GetModPlayer<FishPlayer>().Body;
        int x = (int)body.particles.Min(p => p.Position.X) - (int)body.particles[0].Radius;
        int x2 = (int)body.particles.Max(p => p.Position.X) + (int)body.particles[0].Radius;
        int y = (int)body.particles.Min(p => p.Position.Y) - (int)body.particles[0].Radius;
        int y2 = (int)body.particles.Max(p => p.Position.Y) + (int)body.particles[0].Radius;
        return new Rectangle(x, y, x2 - x, y2 - y);
    }
    #region IL
    private void SuffocateFix(ILContext il)
    {
        var c = new ILCursor(il);

        var suffocateField = typeof(TileID.Sets).GetField(nameof(TileID.Sets.Suffocate));
        if (suffocateField == null) return;
        if (!c.TryGotoNext(i => i.MatchLdsfld(suffocateField))) return;
        c.Index += 3;
        c.EmitLdarg0(); //player
        c.EmitLdarg2(); //x
        c.EmitLdarg3(); //y
        c.EmitDelegate((Player self, int x, int y) =>
        {
            var body = self.GetModPlayer<FishPlayer>().Body;
            if (body == null) return false;
            foreach (var particle in body.particles)
            {
                if (!particle.Grounded || !particle.suffocating) continue;
                    return true;
            }
            return false;
        });
        c.EmitAnd();
    }
    private void UpdateStuff(ILContext il)
    {
        var c = new ILCursor(il);
        var c2 = c.Clone();
        var c3 = c.Clone();

        //hurttile things
        try
        {
            var hurtTileMethod = typeof(Player).GetMethod(nameof(Player.GetHurtTile), BindingFlags.NonPublic | BindingFlags.Instance);
            if (hurtTileMethod == null) return;
            if (!c.TryGotoNext(i => i.MatchCall(hurtTileMethod))) return;
            c.Index--;
            c.RemoveRange(35);

            c.EmitLdarg0(); //player
            c.EmitDelegate((Player self) =>
            {
                var body = self.GetModPlayer<FishPlayer>().Body;
                if (body == null) return;
                foreach (var particle in body.particles)
                {
                    if (!particle.Grounded) continue;
                    self.ApplyTouchDamage(particle.touchingTileType, particle.tileX, particle.tileY);
                }
            });
        }
        catch { }

        //wings
        try
        {
            var wingMovementMethod = typeof(Player).GetMethod(nameof(Player.WingMovement), BindingFlags.Public | BindingFlags.Instance);
            if (wingMovementMethod == null) return;
            if (!c2.TryGotoNext(i => i.MatchCall(wingMovementMethod))) return;
            var jumpField = typeof(Player).GetField(nameof(Player.jump), BindingFlags.Public | BindingFlags.Instance);
            if (jumpField == null) return;
            if (!c2.TryGotoPrev(i => i.MatchLdfld(jumpField))) return;
            c2.Index--;
            c2.RemoveRange(3);
        } 
        catch { }

        //gravity swap controls
        try
        {
            if (!c3.TryGotoNext(i => i.MatchLdfld(typeof(Player).GetField(nameof(Player.gravControl2), BindingFlags.Public | BindingFlags.Instance)))) return;
            if (!c3.TryGotoNext(MoveType.After, i => i.MatchLdfld(typeof(Player).GetField(nameof(Player.controlUp), BindingFlags.Public | BindingFlags.Instance)))) return;
            c3.EmitPop();
            c3.EmitLdarg0();
            c3.EmitLdfld(typeof(Player).GetField(nameof(Player.controlDown), BindingFlags.Public | BindingFlags.Instance));
            if (!c3.TryGotoNext(MoveType.After, i => i.MatchLdfld(typeof(Player).GetField(nameof(Player.releaseUp), BindingFlags.Public | BindingFlags.Instance)))) return;
            c3.EmitPop();
            c3.EmitLdarg0();
            c3.EmitCallvirt(typeof(Player).GetMethod(nameof(Player.GetModPlayer)).MakeGenericMethod(typeof(FishPlayer)));
            c3.EmitLdfld(typeof(FishPlayer).GetField(nameof(controlDownRelease)));
        }
        catch { }
    }
    private void UsestyleFix(ILContext il)
    {
        var c = new ILCursor(il);

        var skipVanillaSwingLabel = c.DefineLabel();

        c.GotoNext(i => i.MatchLdcI4(1)); //itemusestyleid.swing
        c.Index += 5;
        c.EmitBr(skipVanillaSwingLabel);
        c.GotoNext(i => i.MatchLdcI4(7)); //itemusestyleid.drinkold

        c.Index -= 3;
        c.MarkLabel(skipVanillaSwingLabel);

        c.EmitLdarg0(); //player
        c.EmitLdarg3(); //frame
        c.EmitDelegate((Player self, Rectangle frame) =>
        {
            float arc = MathHelper.Pi;
            var body = self.GetModPlayer<FishPlayer>().Body;
            Vector2 pos = body.particles[0].Position;
            Vector2 lookDir;
            if (LockOnHelper.AimedTarget != null && LockOnHelper.AimedTarget.active)
                lookDir = pos.DirectionTo(LockOnHelper.AimedTarget.Center);
            else lookDir = pos.DirectionTo(Main.MouseWorld);

            float itemAnim = self.itemAnimation;
            float p = MathF.Pow((itemAnim / (float)self.itemAnimationMax), 1.4f);
            if (p == 1) 
                self.GetModPlayer<FishPlayer>().startSwingRot = lookDir.ToRotation();
            var startRot = self.GetModPlayer<FishPlayer>().startSwingRot;
            self.direction = MathHelper.WrapAngle(startRot + MathHelper.PiOver2) > 0 ? 1 : -1;

            float rot = self.GetModPlayer<FishPlayer>().startSwingRot; 
            rot += MathHelper.PiOver2 * self.direction;
            rot += arc / 2f;
            rot += p * arc * -self.direction;
            int itemLength = frame.Height;
            pos += new Vector2(0, -itemLength * 0.5f).RotatedBy(rot);
            self.itemLocation = pos;// + frame.Size() / 2f;
            self.itemRotation = rot - MathHelper.PiOver4 * self.direction;
        });
        MonoModHooks.DumpIL(Mod, il);
    }
    private void ProjectileCollision(ILContext il)
    {
        var c = new ILCursor(il);

        var loopIndexA = c.Body.Variables.Count;
        il.Body.Variables.Add(new VariableDefinition(il.Import(typeof(int))));

        c.GotoNext(i => i.MatchLdloc0());

        var loopLabel = il.DefineLabel();
        var endLoopLabel = il.DefineLabel();

        c.EmitLdcI4(0);
        c.EmitStloc(loopIndexA); //for loop index
        c.EmitBr(endLoopLabel);

        c.MarkLabel(loopLabel); //start of loop

        c.GotoNext(i => i.MatchBr(out _));
        c.GotoNext(i => i.MatchBr(out _));
        c.Next.Operand = endLoopLabel; //continue instead of return

        c.GotoNext(i => i.MatchLdarga(1));
        c.Index++;
        c.RemoveRange(3);
        c.EmitLdloc(0); //player
        c.EmitLdloc(loopIndexA);
        c.EmitDelegate((ref Rectangle hitbox, Player plr, int index) =>
        {
            var body = plr.GetModPlayer<FishPlayer>().Body;
            var point = body.particles[index];
            var pos = point.Position;
            var radius = point.Radius;
            return hitbox.CircleVAABBCollision(point.Position, radius);
        });

        c.GotoNext(i => i.MatchBr(out _));
        c.Next.Operand = endLoopLabel; //continue instead of return

        c.GotoNext(i => i.MatchRet());

        c.MarkLabel(endLoopLabel);

        c.EmitLdloc(loopIndexA);
        c.EmitLdcI4(1);
        c.EmitAdd();
        c.EmitStloc(loopIndexA);

        c.EmitLdloc(loopIndexA);
        c.EmitLdarg0();
        c.EmitDelegate((Player self) => self.GetModPlayer<FishPlayer>().Body.particles.Count);
        c.EmitBlt(loopLabel);
    }
    private void NPCColliision(ILContext il)
    {
        var c = new ILCursor(il);

        if (!c.TryGotoNext(MoveType.After, 
            i => i.MatchCall(typeof(Rectangle)
            .GetMethod(nameof(Rectangle.Intersects), 
            BindingFlags.Public | BindingFlags.Instance, 
            [typeof(Rectangle)])))) 
        return;

        c.EmitPop();
        c.EmitLdarg0();
        c.EmitLdloc(5);
        c.EmitDelegate((Player self, Rectangle npcRect) =>
        {
            foreach(var point in self.GetModPlayer<FishPlayer>().Body.particles)
                if (npcRect.CircleVAABBCollision(point.Position, point.Radius)) return true;
            return false;
        });
    }
    #endregion
    #region Detours
    private static void DrownOverride(On_Player.orig_CheckDrowning orig, Player self)
    {
        var body = self.GetModPlayer<FishPlayer>().Body;
        bool shouldDrown = body.particles[0].GetLiquid() == -1; //in air
        bool lungs = self.gills;

        if (lungs && shouldDrown)
            shouldDrown = false;
        if (self.shimmering)
            shouldDrown = false;

        if (Main.myPlayer == self.whoAmI)
        {
            if (shouldDrown)
            {
                self.breathCD++;
                if (self.breathCD >= self.breathCDMax)
                {
                    self.breathCD = 0;
                    self.breath--;
                    if (self.breath == 0)
                    {
                        SoundEngine.PlaySound(23);
                    }
                    if (self.breath <= 0)
                    {
                        self.lifeRegenTime = 0f;
                        self.breath = 0;
                        self.statLife -= 2;
                        if (self.statLife <= 0)
                        {
                            self.statLife = 0;
                            self.KillMe(PlayerDeathReason.ByOther(1), 10.0, 0);
                        }
                    }
                }
            }
            else
            {
                self.breath += 3;
                if (self.breath > self.breathMax)
                {
                    self.breath = self.breathMax;
                }
                self.breathCD = 0;
            }
        }
    }
    #endregion
}