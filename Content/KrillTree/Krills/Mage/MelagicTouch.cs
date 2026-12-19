using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Mage;

public class MelagicTouch : Krill
{
    public override int Level => 2;
    public override Vector2 Position => new(320, 0);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Whirlpool)];
    public override void Apply(Player player) { }
}
