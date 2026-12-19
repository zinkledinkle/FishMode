using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Mage;

public class SharkMagic : Krill
{
    public override int Level => 4;
    public override Vector2 Position => new(580, -100);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Lamprey), typeof(Vortex)];
    public override void Apply(Player player) { }
}
