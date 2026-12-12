# GuGuMod 开发工程

使用《枪火重生》的定制 BepInEx 和 .NET 6 插件接口。工程包含 F7 菜单、界面设置、日志、Canvas 崩溃防护，常规玩法、英雄与瞄准设置，以及本地数据导出。

## 构建

1. 安装 .NET 6.0.428 或更新版本的 SDK。
2. 用定制 BepInEx 运行当前版本游戏一次，将生成的整个 `BepInEx/interop` 文件夹复制到 `GuGuMod.csproj` 旁边，使 `interop/Assembly-CSharp.dll` 存在。游戏更新并重新生成 interop 后，替换项目里的同一文件夹。
3. 在工程目录执行 `dotnet build GuGuMod.csproj -c Release`，或在 Visual Studio 中打开该项目。首次构建可能需要 NuGet 还原 .NET 6 引用包。

输出在 `bin/Release/net6.0/`。GuGuMod 插件、UniverseLib 与 Tomlet 三个 DLL 用于游戏端 `BepInEx/plugins`。同一安装中应只加载一份相同 GUID 的 GuGuMod。构建使用项目内的相对路径，产物写在项目内。

## 游戏内使用

F7 切换菜单。Common 面板调整通用战斗参数，Aim 面板调整瞄准和弱点选项。Heros 面板按英雄分组，点击「加载英雄数据」后展开对应英雄。日志面板显示插件日志，调试面板可导出英雄、技能、武器、秘卷、宠物、赛季、地图和房间挑战等数据。进入能加载对应数据的游戏场景后，点击所需数据的按钮。JSON 写入 `BepInEx/plugins/gugu-dev-GuGuMod/Dumps/`，启用写盘时日志位于该目录同级的 `Logs/`。

## 还原来源

启动、配置、面板和运行时代码来自旧源码，与 918 成品 DLL 交叉核对。本地数据导出沿用原作者源码，与成品的文件名、表访问和序列化调用比对后收录于 `Diagnostics/GameDataExport.cs`。玩法代码位于 `Mods/`。启动时注册玩法组件和 Harmony 补丁，主菜单初始化时挂载组件并加载英雄数据。本版保留本地玩法及数据导出，未集成 GMPro、远程调试、反作弊拦截与模块隐藏逻辑。

`lib/core` 随附当前游戏使用的框架引用，`lib/plugins` 随附与成品匹配的 UniverseLib 和 Tomlet。`interop` 由每位开发者从自己的游戏生成。依赖说明见 [lib/README.md](lib/README.md)。
