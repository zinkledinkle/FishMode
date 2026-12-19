using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Melee;

public class Turtle : Krill
{
    public override int Level => 4;
    public override Vector2 Position => new(-660, -260);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Aquaquake)];
    public override void Apply(Player player) { }
}
