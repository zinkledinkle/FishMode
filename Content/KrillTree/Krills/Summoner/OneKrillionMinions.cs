using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Summoner;

public class OneKrillionMinions : Krill
{
    public override int Level => 5;
    public override Vector2 Position => new(-380, 480);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(MegaMichael)];
    public override void Apply(Player player) { }
}
