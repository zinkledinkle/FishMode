using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Melee;

public class Move : Krill
{
    public override int Level => 4;
    public override Vector2 Position => new(-600, -40);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Bigfin), typeof(ChallengerDeep), typeof(Rippler)];
    public override void Apply(Player player) { }
}
