using FishMode.Common;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Misc;

public class Hydrodynamics : Krill
{
    public override int Level => 2;
    public override Vector2 Position => new(180, 200);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(ImmuneFishtem)];
    public override void Apply(Player player)
    {
        player.GetModPlayer<FishPlayer>().hydrodynamics += 0.5f;
    }
}
