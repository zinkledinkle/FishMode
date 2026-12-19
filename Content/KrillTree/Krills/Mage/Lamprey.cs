using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Mage;

public class Lamprey : Krill
{
    public override int Level => 5;
    public override Vector2 Position => new(680, -40);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Shellekenesis), typeof(Vortex)];
    public override void Apply(Player player) { }
}
