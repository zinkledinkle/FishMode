using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Melee;

public class Excalibut : Krill
{
    public override int Level => 6;
    public override Vector2 Position => new(-820, -100);
    public override IReadOnlyList<Type> UnlockTypes => [];
    public override void Apply(Player player) { }
}
