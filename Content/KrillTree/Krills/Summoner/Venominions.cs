using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Summoner;

public class Venominions : Krill
{
    public override int Level => 2;
    public override Vector2 Position => new(-260, 180);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(MorayEel), typeof(SquidSquwhip)];
    public override void Apply(Player player) { }
}
