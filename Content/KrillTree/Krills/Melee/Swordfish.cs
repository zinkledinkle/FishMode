using FishMode.Common;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace FishMode.Content.KrillTree.Krills.Melee;
public class Swordfish : Krill
{
    public override int Level => 1;
    public override Vector2 Position => new(-100, -40);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(MantisShrimp), typeof(Parryfish)];
    public override void Apply(Player player)
    {
        var speed = player.GetModPlayer<FishPlayer>().Body.particles[0].Velocity.Length();
        speed = MathHelper.Clamp(speed * 0.05f, 0f, 0.15f);
        player.GetDamage(DamageClass.Generic) += speed;
    }
}
