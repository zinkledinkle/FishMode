using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Summoner;

public class SquidSquwhip : Krill
{
    public override int Level => 4;
    public override Vector2 Position => new(-280, 300);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Mitosis)];
    public override void Apply(Player player) { }
}
