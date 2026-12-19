using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Melee;

public class Aquaquake : Krill
{
    public override int Level => 5;
    public override Vector2 Position => new(-760, -200);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(ChallengerDeep), typeof(Excalibut)];
    public override void Apply(Player player) { }
}
