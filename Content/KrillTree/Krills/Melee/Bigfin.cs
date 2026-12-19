using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Melee;

public class Bigfin : Krill
{
    public override int Level => 4;
    public override Vector2 Position => new(-660, 60);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(BulletBass)];
    public override void Apply(Player player) { }
}
