using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Mage;

public class ManaDischarge : Krill
{
    public override int Level => 2;
    public override Vector2 Position => new(260, -100);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Arcanines), typeof(MelagicTouch), typeof(Whirlpool)];
    public override void Apply(Player player) { }
}
