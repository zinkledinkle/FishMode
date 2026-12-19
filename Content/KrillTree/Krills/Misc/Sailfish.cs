using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Misc;

public class Sailfish : Krill
{
    public override int Level => 3;
    public override Vector2 Position => new(240, 380);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Fortifish)];
    public override void Apply(Player player) { }
}
