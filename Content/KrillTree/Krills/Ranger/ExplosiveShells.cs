using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Ranger;

public class ExplosiveShells : Krill
{
    public override int Level => 4;
    public override Vector2 Position => new(260, -480);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(BubbleBombardier)];
    public override void Apply(Player player) { }
}
