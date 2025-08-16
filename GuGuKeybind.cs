using GuGuMod.Config;

using GuGuMod.UI;
using GuGuMod.UI.Widgets;
using UniverseLib.Input;

namespace GuGuMod;

public static class GuGuKeybind
{
    public static void Update()
    {
        // check master toggle
        if (Input.GetKeyDown(ConfigManager.Master_Toggle.Value))
        {
            UIManager.ShowMenu = !UIManager.ShowMenu;
        }
        TimeScaleKeyBindUpdate();
    }

    private static void TimeScaleKeyBindUpdate()
    {
        var widget = TimeScaleWidget.Instance;
        if (widget == null)
        {
            return;
        }
    }
}
