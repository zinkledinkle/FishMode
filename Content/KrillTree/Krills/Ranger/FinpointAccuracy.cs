using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Ranger;

public class FinpointAccuracy : Krill
{
    public override int Level => 2;
    public override Vector2 Position => new(-40, -300);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(ArrowWhisperer)];
    public override void Apply(Player player) { }
}
