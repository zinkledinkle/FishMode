using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Melee;

public class OutTheShuckinWay : Krill
{
    public override int Level => 2;
    public override Vector2 Position => new(-440, -160);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Rippler)];
    public override void Apply(Player player) { }
}
