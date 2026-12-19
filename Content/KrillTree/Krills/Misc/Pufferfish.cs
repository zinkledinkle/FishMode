using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Misc;

public class Pufferfish : Krill
{
    public override int Level => 1;
    public override Vector2 Position => new(160, 100);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Hydrodynamics), typeof(Summoner.Jellyfish)];
    public override void Apply(Player player) { }
}
