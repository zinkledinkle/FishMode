using Daybreak.Mathematics.V1;
using FishMode.Common;
using FishMode.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

namespace FishMode.Content.KrillTree.Krills.Ranger;

public class Bowfin : Krill
{
    private const float MaxRange = 600f;

    public override int Level => 1;
    public override Vector2 Position => new(0, -100);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(BubbleBlower), typeof(PistolShrimp)];
    public override void Apply(Player player) { }
    public class Bowfin_Projectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        private float lilWiggle = 0f;
        private bool enabled = false;
        private float soundTimer = 0;
        private float maxVelocity;
        private static readonly SoundStyle sound = Assets.Sounds.Projectiles.ArrowPaddle.Asset;
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            enabled = source is EntitySource_ItemUse_WithAmmo && projectile.arrow &&
                Main.player[projectile.owner].GetModPlayer<KrillTreePlayer>().KrillTree.IsActivated(Bowfin.ID);
            maxVelocity = projectile.velocity.Length() * 1.5f;
        }
        public override void AI(Projectile projectile)
        {
            if (!enabled) return;
            var npc = LockOnHelper.Enabled ? LockOnHelper.AimedTarget : projectile.FindTargetWithinRange(MaxRange, true);

            lilWiggle = MathHelper.Lerp(lilWiggle, 0.2f, 0.1f);

            if (npc is null) return;
            var dir = projectile.DirectionTo(npc.Hitbox.ClosestContactPoint(projectile.Center));
            var extraVel = dir * 0.65f;
            var dot = Vector2.Dot(Vector2.Normalize(projectile.velocity + extraVel), dir);
            if (dot < 0) return;
            dot = Utils.Remap(dot, -1f, 1f, 0.75f, 1f, true);
            projectile.velocity += extraVel;
            projectile.velocity *= dot;

            if (projectile.velocity.LengthSquared() > maxVelocity * maxVelocity)
                projectile.velocity = Vector2.Normalize(projectile.velocity) * maxVelocity;

            var velocityModifier = projectile.velocity.Length() / 10f;
            lilWiggle = MathHelper.Lerp(lilWiggle, MathF.Sin(Main.GameUpdateCount * 0.065f * velocityModifier) * 1.5f - 0.3f, 0.4f);
            if (soundTimer > 15f)
            {
                SoundEngine.PlaySound(sound with { Pitch = velocityModifier }, projectile.Center);
                Dust.NewDustPerfect(projectile.Center, DustID.UnderwaterBubble, -projectile.velocity);
                soundTimer = 0f;
            } else
            {
                soundTimer += velocityModifier;
            }
        }
        public override bool PreDraw(Projectile projectile, Player player, ref Color lightColor)
        {
            if (!enabled) return base.PreDraw(projectile, player, ref lightColor);
            var pos = projectile.Center - Main.screenPosition;
            var rot = projectile.rotation;
            var tangent = rot.ToRotationVector2();
            pos += new Vector2(-tangent.Y, tangent.X) * 12f * projectile.scale;
            pos += tangent * MathF.Cos(rot) * 2f;

            var tex = Assets.Textures.Projectiles.ArrowFin.Asset.Value;

            Main.spriteBatch.Draw(tex, pos - tangent * 4f * projectile.scale, null, lightColor, rot - lilWiggle, tex.Size() / 2f, projectile.scale, SpriteEffects.FlipHorizontally, 0f);
            Main.spriteBatch.Draw(tex, pos + tangent * 4f * projectile.scale, null, lightColor, rot + lilWiggle, tex.Size() / 2f, projectile.scale, SpriteEffects.None, 0f);

            return base.PreDraw(projectile, player, ref lightColor);
        }
    }
}
