using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Summoner;

public class Bubbler : Krill
{
    public override int Level => 1;
    public override Vector2 Position => new(-160, 100);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Venominions), typeof(WhipperSnapper)];
    public override void Apply(Player player) { }
}
