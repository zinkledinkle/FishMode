using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Summoner;

public class MorayEel : Krill
{
    public override int Level => 2;
    public override Vector2 Position => new(-160, 260);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(SquidSquwhip)];
    public override void Apply(Player player) { }
}
