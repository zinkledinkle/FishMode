using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Summoner;

public class Schooling : Krill
{
    public override int Level => 3;
    public override Vector2 Position => new(-40, 400);
    public override IReadOnlyList<Type> UnlockTypes => [];
    public override void Apply(Player player) { }
}
