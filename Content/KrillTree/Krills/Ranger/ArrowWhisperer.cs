using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Ranger;

public class ArrowWhisperer : Krill
{
    public override int Level => 3;
    public override Vector2 Position => new(-120, -360);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(FinpointAccuracy), typeof(HydrosonicBoom), typeof(QuadrupleFishion), typeof(Sniperfish), typeof(DoubleFishion)];
    public override void Apply(Player player) { }
}
