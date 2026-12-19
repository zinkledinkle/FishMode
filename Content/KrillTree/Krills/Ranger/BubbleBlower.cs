using FishMode.Content.Projectiles;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace FishMode.Content.KrillTree.Krills.Ranger;

public class BubbleBlower : Krill
{
    private const int bubbleDamage = 8;
    private const float bubbleKnockback = 1.4f;
    public override int Level => 1;
    public override Vector2 Position => new(60, -200);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(AmmoEfficiency)];
    public override void Apply(Player player)
    {
        player.GetModPlayer<BubbleBlower_Player>().enabled = true;
    }
    public class BubbleBlower_Player : ModPlayer
    {
        public bool enabled = false;
        private int time = 0;
        private const int timeMax = 5;
        public override void ResetEffects()
        {
            enabled = false;
            time = Math.Max(0, time - 1);
        }
        public override void Load()
        {
            On_Projectile.NewProjectile_IEntitySource_float_float_float_float_int_int_float_int_float_float_float_NewProjectileModifier += static (orig, spawnSource, X, Y, SpeedX, SpeedY, Type, Damage, KnockBack, Owner, ai0, ai1, ai2, mod) =>
            {
                int result = orig(spawnSource, X, Y, SpeedX, SpeedY, Type, Damage, KnockBack, Owner, ai0, ai1, ai2, mod);
                if (Type == BubbleBombardierProjectile.ID) return result;
                var player = Main.player[Owner];
                if (Main.projectile[result].DamageType == DamageClass.Ranged && player.active && !player.dead && player.GetModPlayer<BubbleBlower_Player>().enabled && player.GetModPlayer<BubbleBlower_Player>().time == 0)
                {
                    player.GetModPlayer<BubbleBlower_Player>().time = timeMax;
                    Projectile.NewProjectile(spawnSource, new(X, Y), new Vector2(SpeedX, SpeedY).RotatedByRandom(0.1f) * Main.rand.NextFloat(1.4f, 2f), SmallBubbleProjectile.ID, bubbleDamage, bubbleKnockback, Owner);
                }
                return result;
            };
        }
    }
}
