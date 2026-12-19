using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Summoner;

public class Bubblecrack : Krill
{
    public override int Level => 3;
    public override Vector2 Position => new(-60, 300);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Lionfish), typeof(Schooling)];
    public override void Apply(Player player) { }
}
