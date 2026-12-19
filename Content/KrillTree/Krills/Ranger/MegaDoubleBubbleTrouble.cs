using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Ranger;

public class MegaDoubleBubbleTrouble : Krill
{
    public override int Level => 6;
    public override Vector2 Position => new(0, -660);
    public override IReadOnlyList<Type> UnlockTypes => [];
    public override void Apply(Player player) { }
}
