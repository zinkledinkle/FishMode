using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Melee;

public class Rippler : Krill
{
    public override int Level => 3;
    public override Vector2 Position => new(-520, -100);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(HadopelagicPressure), typeof(Marlin), typeof(Move), typeof(OutTheShuckinWay)];
    public override void Apply(Player player) { }
}
