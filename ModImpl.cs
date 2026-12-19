using FishMode.Content.KrillTree;
using MonoMod.Cil;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using Terraria.GameInput;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.ModLoader.Config.UI;
using Terraria.ModLoader.UI;

namespace FishMode;

partial class ModImpl
{
    public override void Load()
    {
        var method = typeof(UIModConfig).GetMethod("Draw", BindingFlags.Instance | BindingFlags.Public);
        if (method == null) return;
        MonoModHooks.Modify(method, (il) =>
        {
            var c = new ILCursor(il);
            if (!c.TryGotoNext(i => i.MatchCall(typeof(UICommon).GetMethod("TooltipMouseText")))) return;
            c.Index--;
            c.RemoveRange(2);
            c.EmitDelegate(() =>
            {
                var text = UIModConfig.Tooltip;
                if (text.Contains("{UpBind}") && text.Contains("{LockBind}"))
                {
                    var inputMode = PlayerInput.CurrentInputMode;
                    if (inputMode == InputMode.Mouse) inputMode = InputMode.Keyboard;
                    var up = PlayerInput.CurrentProfile.InputModes[inputMode].KeyStatus["Up"].FirstOrDefault();
                    if (string.IsNullOrEmpty(up))
                        up = "{UNBOUND}";
                    var lockon = Keybinds.LockBind.GetAssignedKeys(inputMode).FirstOrDefault();
                    if (string.IsNullOrEmpty(lockon))
                        lockon = "{UNBOUND}";
                    text = text.Replace("{UpBind}", up).Replace("{LockBind}", lockon);
                }
                UICommon.TooltipMouseText(text);
            });
        });
    }
    public override void PostSetupContent()
    {
        KrillTree.EvaluateUnlocks();
    }
}
public class FishModeConfig : ModConfig
{
    [Header("Controls")]
    public override ConfigScope Mode => ConfigScope.ClientSide;
    public enum MovementType
    {
        LookAndLock,
        WASD
    }
    [Cycle]
    [DefaultValue(MovementType.LookAndLock)]
    public MovementType MovementMode {  get; set; }

    [Header("Visual")]
    [DefaultValue(true)]
    public bool AccuratePlayerLighting { get; set; }

    [Header("CrossMod")]
    [JITWhenModsEnabled("DragonLens")]
    [DefaultValue(false)]
    public bool DragonLensPixelateRadialHitboxes { get; set; }


    [Header("Experimental")]

    [DefaultValue(16f)]
    [Range(12f, 64f)]
    public int BodyWidth { get; set; }
    [DefaultValue(10f)]
    [Range(5f, 120f)]
    public int BaseSegmentLength { get; set; }
    [DefaultValue(false)]
    public bool DebugDraw { get; set; }
}