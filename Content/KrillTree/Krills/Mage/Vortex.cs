using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Mage;

public class Vortex : Krill
{
    public override int Level => 5;
    public override Vector2 Position => new(680, -160);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Lamprey), typeof(Shellekenesis), typeof(GannetBlast)];
    public override void Apply(Player player) { }
}
