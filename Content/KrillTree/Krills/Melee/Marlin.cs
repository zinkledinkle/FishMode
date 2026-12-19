using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Melee;

public class Marlin : Krill
{
    public override int Level => 3;
    public override Vector2 Position => new(-440, -40);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Rippler), typeof(TriggerfishJaws)];
    public override void Apply(Player player) { }
}
