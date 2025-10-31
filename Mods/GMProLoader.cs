using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static ak.wwise.core;

namespace GuGuMod.Mods
{
    class GMProLoader
    {
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern IntPtr LoadLibrary(string dllPath);

        [DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
        public static extern IntPtr GetProcAddress(IntPtr hModule, string procName);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool FreeLibrary(IntPtr hModule);


        // 1. SetUIVisibility: void (BOOL show)
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void SetUIVisibilityDelegate([MarshalAs(UnmanagedType.Bool)] bool show);

        // 2. GetUIVisibility: BOOL ()
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public delegate bool GetUIVisibilityDelegate();

        // 3. InitializeMod: BOOL (LPVOID dwModule)
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public delegate bool InitializeModDelegate(IntPtr dwModule);

        // 4. RemoteRunScript: void (const char* script)
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void RemoteRunScriptDelegate([MarshalAs(UnmanagedType.LPStr)] string script);

        private  static string GMProDllPath = Path.Combine(Directory.GetCurrentDirectory(), "BepInEx", "GMPro", "GMPro.dll");

        private static IntPtr hModule = IntPtr.Zero;

        public static bool LoadGMPro() {
            GMProDllPath = Path.Combine(Directory.GetCurrentDirectory(), "BepInEx","GMPro","GMpro.dll");
            GuGuCore.Log($"GMPro 路径{GMProDllPath}");
            hModule =  LoadDll();
            if (hModule == IntPtr.Zero) {
                return false;
            }
            Thread.Sleep(3000);
            if (!InitGMpro(hModule)) { 

                return false;
            }

            return true;
        }

        private static IntPtr LoadDll() {
            IntPtr hModule = LoadLibrary(GMProDllPath);
            if (hModule == IntPtr.Zero) {
                GuGuCore.LogError("GMPro 注入失败");
                return IntPtr.Zero;
            }

            return hModule;
        }

        private static bool InitGMpro(IntPtr hModule) {
            IntPtr SetUIVisibilityPtr = GetProcAddress(hModule, "SetUIVisibility");
            IntPtr InitializeModPtr = GetProcAddress(hModule, "InitializeMod");
            IntPtr RemoteRunScriptPtr = GetProcAddress(hModule, "RemoteRunScript");

            if (SetUIVisibilityPtr == IntPtr.Zero) { 
                GuGuCore.LogError("GMPro SetUIVisibility 函数未找到");
                return false;
            }
            if (InitializeModPtr == IntPtr.Zero)
            {
                GuGuCore.LogError("GMPro InitializeMod 函数未找到");
                return false;
            }
            if (RemoteRunScriptPtr == IntPtr.Zero)
            {
                GuGuCore.LogError("GMPro RemoteRunScript 函数未找到");
                return false;
            }

            SetUIVisibilityDelegate setUIVisibility = Marshal.GetDelegateForFunctionPointer<SetUIVisibilityDelegate>(SetUIVisibilityPtr);
            InitializeModDelegate initializeMod = Marshal.GetDelegateForFunctionPointer<InitializeModDelegate>(InitializeModPtr);
            RemoteRunScriptDelegate remoteRunScript = Marshal.GetDelegateForFunctionPointer<RemoteRunScriptDelegate>(RemoteRunScriptPtr);

            //隐藏UI执行
            setUIVisibility(false);

            //执行初始化
            if (!initializeMod(hModule))
            {
                GuGuCore.LogError("GMPro 初始化失败");
                return false;
            }
            GuGuCore.Log("GMPro 加载成功");
            Thread.Sleep(3000);
            //执行脚本
            remoteRunScript("print(\"Lua Script Remote Execute Success\")");
            GuGuCore.Log("GMPro 运行测试通过");
            return true;
        }

        public static void RemoteRunScript(string script) {
            IntPtr RemoteRunScriptPtr = GetProcAddress(hModule, "RemoteRunScript");
            if (RemoteRunScriptPtr == IntPtr.Zero)
            {
                GuGuCore.LogError("GMPro RemoteRunScript 函数未找到");
                return ;
            }

            RemoteRunScriptDelegate remoteRunScript = Marshal.GetDelegateForFunctionPointer<RemoteRunScriptDelegate>(RemoteRunScriptPtr);

            remoteRunScript(script);

        }


    }
}
