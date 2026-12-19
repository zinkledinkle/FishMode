using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Melee;

public class Parryfish : Krill
{
    public override int Level => 1;
    public override Vector2 Position => new(-200, -20);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(BobbitWorm)];
    public override void Apply(Player player) { }
}
