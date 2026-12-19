using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;

namespace FishMode.Content.KrillTree.Krills.Misc;

public class Gillpower : Krill
{
    public override int Level => 1;
    public override Vector2 Position => new(80, 180);
    public override IReadOnlyList<Type> UnlockTypes => [typeof(Echolocation), typeof(Hydrodynamics)];
    public override void Apply(Player player) { }
}
