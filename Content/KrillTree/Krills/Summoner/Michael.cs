using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Summoner;

public class Michael : Krill
{
    public override int Level => 3;
    public override Vector2 Position => new(-380, 60);
    public override IReadOnlyList<Type> UnlockTypes => [];
    public override void Apply(Player player) { }
}
