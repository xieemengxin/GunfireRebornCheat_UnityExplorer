using GuGuMod.UI;
#if CPP
#if UNHOLLOWER

#else
using Il2CppInterop.Runtime.Injection;
#endif
#endif

namespace GuGuMod;

public class GuGuBehaviour : MonoBehaviour
{
    internal static GuGuBehaviour Instance { get; private set; }

#if CPP
    public GuGuBehaviour(IntPtr ptr) : base(ptr) { }
#endif

    internal static void Setup()
    {
#if CPP
        ClassInjector.RegisterTypeInIl2Cpp<GuGuBehaviour>();
#endif

        GameObject obj = new("GuGuBehaviour");
        DontDestroyOnLoad(obj);
        obj.hideFlags = HideFlags.HideAndDontSave;
        Instance = obj.AddComponent<GuGuBehaviour>();
    }

    internal void Update()
    {
        GuGuCore.Update();
    }

    // For editor, to clean up objects

    internal void OnDestroy()
    {
        OnApplicationQuit();
    }

    internal bool quitting;

    internal void OnApplicationQuit()
    {
        if (quitting) return;
        quitting = true;
        if (UIManager.UIRoot)
            TryDestroy(UIManager.UIRoot.transform.root.gameObject);

        TryDestroy((typeof(Universe).Assembly.GetType("UniverseLib.UniversalBehaviour")
            .GetProperty("Instance", BindingFlags.Static | BindingFlags.NonPublic)
            .GetValue(null, null)
            as Component).gameObject);

        TryDestroy(this.gameObject);
    }

    internal void TryDestroy(GameObject obj)
    {
        try
        {
            if (obj)
            {
                Destroy(obj);
            }
        }
        catch (Exception e)
        {
            GuGuCore.LogError($"Destroy Error!! {e.Message}");
        }
    }
}
