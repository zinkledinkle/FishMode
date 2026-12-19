using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Summoner;

public class WhipperSnapper : Krill
{
    public override int Level => 2;
    public override Vector2 Position => new(-280, 80);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Biodiversity), typeof(Bubbler), typeof(Michael)];
    public override void Apply(Player player) { }
}
