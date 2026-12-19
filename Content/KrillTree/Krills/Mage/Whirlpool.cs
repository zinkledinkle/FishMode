using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Mage;

public class Whirlpool : Krill
{
    public override int Level => 3;
    public override Vector2 Position => new(380, -100);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(FyshticArts), typeof(VampireSquid)];
    public override void Apply(Player player) { }
}
