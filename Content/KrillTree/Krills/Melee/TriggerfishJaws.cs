using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Melee;

public class TriggerfishJaws : Krill
{
    public override int Level => 2;
    public override Vector2 Position => new(-360, -100);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Marlin), typeof(OutTheShuckinWay)];
    public override void Apply(Player player) { }
}
