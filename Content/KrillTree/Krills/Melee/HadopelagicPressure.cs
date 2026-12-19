using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Melee;

public class HadopelagicPressure : Krill
{
    public override int Level => 3;
    public override Vector2 Position => new(-600, -160);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(ChallengerDeep), typeof(Turtle)];
    public override void Apply(Player player) { }
}
