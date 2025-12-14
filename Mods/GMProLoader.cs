using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO;
using static ak.wwise.core;
using System.ComponentModel;

namespace GuGuMod.Mods
{
    class GMProLoader
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr LoadLibraryEx(string lpFileName, IntPtr hFile, uint dwFlags);

        const uint LOAD_WITH_ALTERED_SEARCH_PATH = 0x00000008;

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern IntPtr LoadLibrary(string dllPath);

        [DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
        public static extern IntPtr GetProcAddress(IntPtr hModule, string procName);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool FreeLibrary(IntPtr hModule);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool SetDllDirectory(string lpPathName);

        [DllImport("kernel32.dll")]
        static extern uint GetLastError();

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

        // 5. FinalizeHiding: void () - 在所有GetProcAddress调用完成后调用，安装内存保护Hook并擦除PE头
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void FinalizeHidingDelegate();

        private  static string GMProDllPath = Path.Combine(Directory.GetCurrentDirectory(), "BepInEx", "GMPro", "GMPro.dll");

        private static IntPtr hModule = IntPtr.Zero;

        // 保存委托为全局变量（FinalizeHiding 后 PE 头被擦除，GetProcAddress 无法工作）
        private static SetUIVisibilityDelegate _setUIVisibility = null;
        private static GetUIVisibilityDelegate _getUIVisibility = null;
        private static InitializeModDelegate _initializeMod = null;
        private static RemoteRunScriptDelegate _remoteRunScript = null;
        private static bool _isInitialized = false;

        public static bool LoadGMPro(bool isSteam) {
            GMProDllPath = Path.Combine(Directory.GetCurrentDirectory(), "BepInEx", "GMPro", "GMPro.dll");
            GuGuCore.LogWarning($"GMPro 路径{GMProDllPath}");
            hModule = LoadDll();
            if (hModule == IntPtr.Zero)
            {
                return false;
            }
        //    Thread.Sleep(1000);

            if (!isSteam || !InitGMpro(hModule))
            {
                return false;
            }

            return true;
        }

        private static IntPtr LoadDll()
        {
            GuGuCore.LogWarning("使用 LoadLibrary 方式加载 GMPro (DLL内部会Hook避免检测)...");

            // 首先检查文件是否存在
            if (!File.Exists(GMProDllPath))
            {
                GuGuCore.LogError($"DLL 文件不存在: {GMProDllPath}");
                return IntPtr.Zero;
            }

            // 获取完整路径
            string fullPath = Path.GetFullPath(GMProDllPath);
            GuGuCore.LogWarning($"尝试加载 DLL: {fullPath}");

            // 设置 DLL 目录（用于解决依赖问题）
            string dllDirectory = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(dllDirectory))
            {
                SetDllDirectory(dllDirectory);
            }

            // 调用 LoadLibrary 并立即获取错误
           IntPtr hModule = LoadLibraryEx(fullPath, IntPtr.Zero, LOAD_WITH_ALTERED_SEARCH_PATH);

            int lastError = Marshal.GetLastWin32Error(); // 必须立即获取！

            if (hModule == IntPtr.Zero)
            {
                string errorMessage = new Win32Exception(lastError).Message;
                GuGuCore.LogError($"GMPro 注入失败");
                GuGuCore.LogError($"  错误代码: {lastError} (0x{lastError:X})");
                GuGuCore.LogError($"  错误信息: {errorMessage}");
                GuGuCore.LogError($"  DLL 路径: {fullPath}");
                GuGuCore.LogError($"  进程架构: {(Environment.Is64BitProcess ? "x64" : "x86")}");

                // 如果错误代码仍然是 0，尝试其他诊断方法
                if (lastError == 0)
                {
                    GuGuCore.LogError("未能获取有效的错误代码，可能原因：");
                    GuGuCore.LogError("  1. DLL 架构不匹配（32/64位）");
                    GuGuCore.LogError("  2. DLL 依赖项缺失");
                    GuGuCore.LogError("  3. DLL 的 DllMain 返回了 FALSE");
                    GuGuCore.LogError("  4. DLL 文件损坏或不是有效的 PE 文件");
                }

                return IntPtr.Zero;
            }

            GuGuCore.LogWarning($"GMPro 成功加载到 0x{hModule.ToInt64():X}");
            return hModule;
        }

        private static IntPtr GetGMProFunc(string functionName) {
            return GetProcAddress(hModule, functionName);
        }

        private static bool InitGMpro(IntPtr hModule) {
            // 获取所有需要的函数地址（必须在 FinalizeHiding 之前完成）
            IntPtr SetUIVisibilityPtr = GetGMProFunc("SetUIVisibility");
            IntPtr InitializeModPtr = GetGMProFunc("InitializeMod");
            IntPtr RemoteRunScriptPtr = GetGMProFunc("RemoteRunScript");
            IntPtr FinalizeHidingPtr = GetGMProFunc("FinalizeHiding");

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
            if (FinalizeHidingPtr == IntPtr.Zero)
            {
                GuGuCore.LogWarning("GMPro FinalizeHiding 函数未找到（可选功能）");
                // 不返回 false，因为这是可选功能
            }

            // 转换为委托并保存到全局变量（必须在 FinalizeHiding 之前完成）
            _setUIVisibility = Marshal.GetDelegateForFunctionPointer<SetUIVisibilityDelegate>(SetUIVisibilityPtr);
            _initializeMod = Marshal.GetDelegateForFunctionPointer<InitializeModDelegate>(InitializeModPtr);
            _remoteRunScript = Marshal.GetDelegateForFunctionPointer<RemoteRunScriptDelegate>(RemoteRunScriptPtr);

            FinalizeHidingDelegate finalizeHiding = FinalizeHidingPtr != IntPtr.Zero
                ? Marshal.GetDelegateForFunctionPointer<FinalizeHidingDelegate>(FinalizeHidingPtr)
                : null;

            // 所有 GetProcAddress 调用完成，现在可以完成隐藏了
            // 这会安装内存保护 Hook 并擦除 PE 头
            // 注意：此后 GetProcAddress 将无法工作，必须使用已保存的委托
            if (finalizeHiding != null)
            {
                GuGuCore.LogWarning("GMPro 正在完成模块隐藏...");
                finalizeHiding();
                GuGuCore.LogWarning("GMPro 模块隐藏完成");
            }

            //隐藏UI执行
            _setUIVisibility(false);
            GuGuCore.LogWarning("GMPro 隐藏UI执行");

            //执行初始化
            if (!_initializeMod(hModule))
            {
                GuGuCore.LogError("GMPro 初始化失败");
                return false;
            }

            _isInitialized = true;
            GuGuCore.LogWarning("GMPro 加载成功");
            Thread.Sleep(3000);

            //执行脚本测试
            _remoteRunScript("print(\"Lua Script Remote Execute Success\")");
            GuGuCore.LogWarning("GMPro 运行测试通过");
            return true;
        }

        /// <summary>
        /// 执行远程脚本（使用初始化时保存的委托，无需 GetProcAddress）
        /// </summary>
        public static void RemoteRunScript(string script) {
            if (!_isInitialized || _remoteRunScript == null)
            {
                GuGuCore.LogError("GMPro 未初始化，无法执行脚本");
                return;
            }

            _remoteRunScript(script);
        }

        /// <summary>
        /// 设置UI可见性（使用初始化时保存的委托）
        /// </summary>
        public static void SetUIVisibility(bool show) {
            if (!_isInitialized || _setUIVisibility == null)
            {
                GuGuCore.LogError("GMPro 未初始化");
                return;
            }

            _setUIVisibility(show);
        }

        /// <summary>
        /// 检查 GMPro 是否已初始化
        /// </summary>
        public static bool IsInitialized => _isInitialized;

        public static bool UnloadGMPro() {
            if (hModule == IntPtr.Zero) {
                return false;
            }

            bool result = FreeLibrary(hModule);
            GuGuCore.LogWarning($"GMPro 模块已卸载: {result}");

            if (result) {
                hModule = IntPtr.Zero;
                // 清理保存的委托
                _setUIVisibility = null;
                _getUIVisibility = null;
                _initializeMod = null;
                _remoteRunScript = null;
                _isInitialized = false;
            }

            return result;
        }


    }
}
