using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Melee;

public class ChallengerDeep : Krill
{
    public override int Level => 5;
    public override Vector2 Position => new(-700, -100);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Aquaquake), typeof(BulletBass), typeof(Excalibut), typeof(Move)];
    public override void Apply(Player player) { }
}
