using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Misc;

public class SlipperyScales : Krill
{
    public override int Level => 4;
    public override Vector2 Position => new(500, 340);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Electrogenesis), typeof(Frogfish)];
    public override void Apply(Player player) { }
}
