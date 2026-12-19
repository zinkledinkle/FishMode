using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Summoner;

public class SuperMichael : Krill
{
    public override int Level => 5;
    public override Vector2 Position => new(-460, 400);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(MegaMichael)];
    public override void Apply(Player player) { }
}
