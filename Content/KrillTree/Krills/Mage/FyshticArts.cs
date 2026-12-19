using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Mage;

public class FyshticArts : Krill
{
    public override int Level => 3;
    public override Vector2 Position => new(480, -160);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(GannetBlast), typeof(SharkMagic)];
    public override void Apply(Player player) { }
}
