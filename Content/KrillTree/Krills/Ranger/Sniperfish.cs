using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Ranger;

public class Sniperfish : Krill
{
    public override int Level => 5;
    public override Vector2 Position => new(-160, -480);
    public override IReadOnlyList<Type> UnlockTypes => [];
    public override void Apply(Player player) { }
}
