using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Mage;

public class GannetBlast : Krill
{
    public override int Level => 4;
    public override Vector2 Position => new(580, -200);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Vortex)];
    public override void Apply(Player player) { }
}
