# LI清 · LIClear





> 本文件包含中文版与英文版（中文在前，English Documentation below）。 / This file contains Chinese and English documentation (Chinese first, English below).





> 一款简洁、轻量的 Windows 内存自动清理工具。面向不懂技术的普通用户，双击即用。





![LI清 图标](docs/screenshots/icon.png)





| 概览（中文） | 设置（中文） |


| --- | --- |


| ![概览](docs/screenshots/overview.png) | ![设置](docs/screenshots/settings.png) |


| Overview (English) | Settings (English) |


| ![Overview EN](docs/screenshots/overview-en.png) | ![Settings EN](docs/screenshots/settings-en.png) |





> v2.4.0 成品版新增：卡片背景透明度 0%~100%、蓝奏云第二下载资源；v2.1.0 的四款界面风格与昼夜模式仍可在“设置 → 外观”中切换。







| --- | --- |


















## v2.4.0 本次更新（成品版专属）/ What's New in v2.4.0 (Full Edition)

- **修复拉伸窗口时自定义背景图错位**：背景绘制统一到设计坐标系（`UiTheme.DesignContentRect` + `UiTheme.CoverRect`），任意窗口尺寸下图片都能正确居中覆盖，不再漂移变形。
- **液态玻璃 / 磨砂玻璃效果大幅增强**：液态玻璃新增彩色折射光晕、厚玻璃投影、顶部高光、底部反光、斜向镜面扫光与双层描边；磨砂玻璃加入乳白雾化渐变、约 3 倍密度磨砂颗粒、对角拉丝纹理与内侧高光描边。







- **卡片背景透明度 0%~100%**：设置 → 外观 新增滑块，实时生效并保存（`WindowOpacity=`）；0% 约 10% 不透明（最低可见），100% 完全不透明。




- **第二下载资源（蓝奏云）**：设置 → 更新 新增 `https://wwbhj.lanzouu.com/ipMjs4k37bab`（密码 `808w`）；点“打开备用下载”自动复制密码到剪贴板并打开网页。


- **版本更新记录**：新增 `版本更新记录.md`（中英双语，按成品版/开源版分列 v1.0.0 → v2.4.0），随两个压缩包分发。


- 版本号 2.4.0；成品版功能更完整，开源版仅同步版本与文档，保持完全离线。





## v2.1.0 双版本 / Two Editions





- **成品版（Full Edition）**：需求 2 + 3 + 4 + 5 + 6（需求 1 已取消）—— 联网自动/手动更新检查、启动自动检查开关、设置页下载量统计、界面风格与昼夜主题、背景自定义、首次运行用户须知、GitHub ★ Star 提醒；v2.4.0 起加入透明度、蓝奏云第二下载资源。


- **开源版（Open-source Edition）**：仅需求 3（GitHub ★ Star 提醒）；不含联网更新、下载量统计、界面风格/主题/背景自定义、首次运行须知及全部成品版专属功能，保持完全离线。


- 两个版本的更新源/统计源均通过发布配置或环境变量 `LIQING_REPO`、`LIQING_UPDATE_FEED`、`LIQING_STATS_URL` 配置；未配置时界面会明确提示“未配置更新源/统计源”。





## v2.1.0 界面风格与昼夜主题（成品版）





- 四种界面风格：**经典 / 液态玻璃 / 磨砂玻璃 / 极简**；开源版保持经典风格。


- 三种昼夜模式：**跟随系统 / 白天 / 夜晚**。“跟随系统”会随 Windows 应用深浅色设置变化自动切换。


- 保留五种主题预设（青玉 / 海蓝 / 紫罗兰 / 暖阳 / 石墨）、自定义强调色和背景图片；所有页面统一适配深浅色与各界面风格；设置立即生效并自动保存。





## 功能





- **一键清理**：默认仅释放后台进程的空闲工作集（`EmptyWorkingSet`），不结束进程、不删文件。可选开启“清理时结束未排除程序”（默认关闭，开启前会要求确认）。


- **自动清理**：默认开启，每 15 分钟一次，可选 5 / 15 / 30 / 60 分钟；显示下次清理时间和上次结果。


- **侧栏链接**：左侧栏提供 `GitHub`（@LI2476，https://github.com/LI2476/LI-QING）和 `QQ 主页`（QQ 2476540341，https://user.qzone.qq.com/2476540341）两张卡片，点击后用默认浏览器打开；打不开时会把链接复制到剪贴板并提示。


- **中英界面切换**：左侧栏“界面语言 中文 | EN”即时切换所有页面、托盘菜单、确认框与提示文字；语言写入配置（`Language=zh|en`），重启后保持。应用名“LI清”与进程名保持原样。


- **排除能力**：


  - 手动输入程序名（忽略 `.exe` 后缀和大小写，也接受粘贴完整路径）；


  - 从“正在运行的程序”列表一键 `+ 排除`，可随时 `移除`；


  - “正在运行的程序”显示**真实程序图标**（从进程 exe 提取，缺失或系统无图标时回退为字母徽章，缓存上限 240 个），并提供两种查看模式：**任务管理器**（每个进程单独列出 PID 与内存，像 Windows 任务管理器）和**折叠分组**（按程序名合并同程序的全部进程，显示进程数与总内存，点箭头展开/折叠）。每一行、每个分组都标注类别胶囊：`应用` / `后台` / `系统` / `安全`。


  - 右侧列表每次可见 **8 行**，支持鼠标滚轮与右侧滚动条，列出当前用户会话里的全部普通进程（本工具自身除外，不再限定 8 个或 120 个）；受系统保护或安全软件的行显示灰色“受保护”按钮，不能加入排除名单，也不会被结束。


- **清理时结束未排除程序（可选，默认关闭）**：设置页新增开关，打开时弹出确认；之后手动清理和后台自动清理都会结束当前用户会话中未加入排除名单的普通程序，并统计结束数量。程序自身、其它登录会话、Windows 标记为关键/系统的程序、Windows 系统目录中的程序、安全软件/虚拟化服务以及排除名单中的程序始终跳过；普通前台/可见窗口/最近活跃/小进程在开启该模式后属于可结束对象。结束失败会提示并计数，不会悄悄失败。


- **自动规避正在使用与重要进程**：


  - 当前前台程序；最近 10 分钟内用过的程序；拥有可见窗口的程序；


  - Windows 核心/关键进程、安全软件、虚拟化服务；


  - 其它登录会话进程；工作集 < 16 MB 的后台进程；


  - Windows 标记为 Critical 的进程；程序自身；用户排除名单。


- **深度清理（开关必须真实生效）**：打开开关时立即执行一次真实清理验证（清空 Windows 备用内存缓存，`NtSetSystemInformation` / `MemoryPurgeStandbyList` + `SeProfileSingleProcessPrivilege`）。只有验证成功，开关才会保持开启，之后每次清理都会包含深度清理；验证失败开关自动保持关闭，并提示原因，不会出现“显示已开启但实际未执行”。非管理员点击开关会引导通过 UAC 以管理员身份重启。


- **深度清理前提（一键配置）**：设置页“深度清理前提”开关紧邻深度清理。打开时会自动准备所需条件：必要时通过 UAC 以管理员身份重启、启用 `SeProfileSingleProcessPrivilege`，并在当前用户登录时创建/更新高权限计划任务（`LIClearDeepClean`，以 `--minimized --elevated` 启动）；配置后立即执行一次真实深度清理验证。只有配置并验证成功才保持开启，失败自动保持关闭并提示原因。关闭开关会撤销本次进程特权并删除该计划任务。此后清理时若深度清理失效，会自动关闭深度清理与前提开关并回退标准清理。


- **打开数据目录（修复报错）**：优先用 ShellExecute 打开配置/日志目录，失败时回退 `%WINDIR%\explorer.exe`；目录创建或资源管理器启动失败时不崩溃，复制实际路径并弹出提示。修复了旧版在目录创建失败后仍调用 explorer 而导致资源管理器报错的问题。


- **托盘常驻**：关闭/最小化到托盘继续后台运行；托盘右键菜单（打开主界面 / 立即清理 / 自动清理 / 退出）；单实例运行，再次双击会唤起已有窗口。


- **开机自动启动**：写入 HKCU Run 启动项（值名 `LIClear`，带 `--minimized`，登录后缩到托盘静默运行）；当“深度清理前提”开启时，同时通过高权限登录计划任务（`LIClearDeepClean`）启动，保证后台自动清理也能使用深度清理。


- **低开销**：空闲时仅 1 秒一次的轻量定时器；窗口隐藏后不重绘界面；空闲工作集约 45 MB；无需 .NET 安装、无外部依赖；开源版单文件约 260 KB。


- **自适应 DPI**：Windows 10/11 高 DPI（已在 175% 缩放下验证）清晰显示；窗口固定 960×636 逻辑尺寸，圆角无边框、可拖动。


- **配置容错**：损坏或缺失的配置会安全回退默认值；配置保存采用临时文件替换；UI 线程外的清理任务不会阻塞界面。


- **隐私**：成品版仅在开启自动检查更新、手动检查更新或刷新下载统计时访问配置的更新/统计地址，不上传个人数据；开源版完全离线。日志只记录时间、模式、计数、释放量与耗时。





## 品牌与图标





- 左上角品牌图案使用桌面应用图标；菜单栏右上角不显示多余图标；应用名显示为 **LI清**。


- 应用图标由 `tools/IconGen.cs` 程序化生成：青绿色圆角底，中央是一根带金色金手指的白色内存条，内存条上写深绿色 `清`，下方有清洁气泡，左上角嵌琥珀色 `LI` 徽章；同时包含内存条与“清”的含义。


- 侧栏下方提供 GitHub / QQ 主页卡片与“界面语言 中文 | EN”分段开关。





## 运行环境





- Windows 10 / Windows 11 x64（依赖系统内置 .NET Framework 4.8，Win10/11 自带）。


- 开发机使用 .NET Framework 4.x 自带的 `csc.exe` 编译（C# 5 语法），因此无需安装 .NET SDK。


- 程序清单为 `asInvoker`：默认普通权限；深度清理会通过设置页提示以管理员身份重启（ShellExecute `runas`）。





## 快速开始





直接使用：成品版解压 `dist/LI清_成品版_v2.4.0.zip`，开源版解压 `dist/LI清_开源版_v2.4.0.zip`，分别双击对应文件夹里的 `LI清.exe`。详见包内使用说明。





开发与构建：





```powershell


python tools/build.py --test                  # 编译并运行 193 项测试


python tools/build.py --edition full          # 生成成品版与 dist/LI清_成品版_v2.4.0.zip


python tools/build.py --edition oss           # 生成开源版与 dist/LI清_开源版_v2.4.0.zip


python tools/build.py --no-package --edition full # 只编译开发版 dist/LI清.exe


```





编译器路径默认 `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe`。





## 项目结构





```


LI清项目/


├─ src/                     # C# 5 WinForms 源码（无需 Designer 文件，全部代码自绘）


│  ├─ Program.cs            # 入口、单实例、启动参数、异常兜底


│  ├─ MainForm.cs           # 窗口、托盘、计时器、输入、命中测试、状态流转


│  ├─ MainForm.Paint.cs     # 通用绘制（侧栏、标题、按钮、开关、Toast）


│  ├─ MainForm.Overview.cs  # 概览页


│  ├─ MainForm.Exclusions.cs# 排除名单页


│  ├─ MainForm.Settings.cs  # 设置页（结束模式开关、深度清理验证、前提配置与提权、打开数据目录）


│  ├─ UiTheme.cs            # 配色、字体、圆角、渐变弧等绘制基础


│  ├─ Icons.cs              # 矢量图标


│  ├─ ProcessPolicy.cs      # 清理策略：排除、活跃、关键进程分类（纯逻辑）


│  ├─ Cleaner.cs            # 进程枚举、EmptyWorkingSet、TerminateProcess 结束模式、深度清理、运行程序聚合


│  ├─ Native.cs             # Win32/NTDLL P/Invoke


│  ├─ AppConfig.cs          # 配置存储、旧品牌迁移、开机启动管理、格式化工具


│  ├─ Loc.cs                # 中英文文案与语言状态（Loc.T / Loc.F）


│  ├─ CleanLog.cs           # 清理日志与轮换






│  ├─ UpdateService.cs      # 更新检查与下载量统计（成品版）




│  ├─ MainForm.V2.Settings.cs # 外观/更新页绘制与控件布局


│  ├─ AssemblyInfo.cs       # 版本 2.4.0.0


│  └─ app.manifest          # asInvoker + DPI aware + Win10/11 支持声明


├─ tests/RunTests.cs        # 193 项测试 + 真实进程工作集回收/结束集成测试


├─ assets/app.ico           # 应用图标（由 tools/IconGen.cs 生成）


├─ tools/build.py           # 编译、测试、打包脚本






├─ 版本更新记录.md          # 各版本更新内容（成品版 / 开源版分列）


├─ tools/IconGen.cs         # 图标生成器（内存条 + 清 + LI）


├─ docs/screenshots/        # 真实运行截图与图标预览


├─ dist/                    # 发布目录与 zip 包


├─ 使用说明.txt             # 面向最终用户的说明


└─ README.md


```





## 关键设计





### 1. 清理策略（`ProcessPolicy.cs`）





`Classify(facts, exclusions, foregroundName, recentActive, sessionId, now)` 的跳过顺序：





1. `Self` — 本进程；


2. `OtherSession` — 其它 Windows 登录会话的进程；


3. `AlwaysProtected` — 系统关键进程/安全软件/虚拟化服务；


4. `UserExcluded` — 用户手工排除名单（忽略大小写与 `.exe`）；


5. `Foreground` — 清理开始时的前台进程；


6. `RecentActive` — 最近 10 分钟内处于前台或由前台切换走的进程；


7. `VisibleWindow` — `EnumWindows` 发现未最小化、非 cloak、有标题的顶层窗口；


8. `Critical` — `IsProcessCritical` 为真；


9. `Small` — 工作集小于 16 MB；


10. 其余才允许回收工作集。





清理时先做“廉价分类”，真正调用 `TrimPid` 前还会再次检查实时前台进程名，防止清理过程中用户切换到该程序。标准模式下的 `TrimPid` 只使用 `EmptyWorkingSet`，从不调用 `TerminateProcess`。





### 2. 自动清理与状态





- 界面定时器 1 秒触发：仅在概览页可见时刷新内存并重绘；隐藏到托盘或处于其它页面时不做无谓重绘。


- `nextAutoLocal` 到点且 `AutoClean` 开启时触发后台清理；`cleaning` 标志防止手动/自动重入；完成后重置下次时间。


- 前台窗口句柄变化时记录前后两个进程名到最近活跃表（按名称存 10 分钟），每 2 分钟清理过期项。


- 清理在后台线程执行，结果回到 UI 线程后保存配置、写日志、更新托盘气泡与界面。





### 3. 存储与兼容性





- 配置优先写 `%APPDATA%\LI清`；若不可写自动改用程序目录下的 `data\`；便携与受限环境都能工作。


- 首次启动时会自动导入早期版本保存的排除名单等设置（如有）。


- 清理日志 `clean.log` 超过 256 KB 时轮换为 `.old`。


- 配置读取对非法布尔值/间隔/排除项逐项容错，回退默认值。


- `ConfigStore.SaveTo` 使用 `.tmp` + `File.Replace`（失败时 `File.Copy` 回退），避免写一半损坏。





### 4. 深度清理与前提配置（必须真实生效）





- 打开“深度清理”开关时，程序先执行一次**真实**的深度清理验证（`NtSetSystemInformation(SystemMemoryListInformation=80, MemoryPurgeStandbyList=4)`）。非管理员会先通过 UAC 提权重启并自动回到设置页。


- 验证成功：配置写入 `DeepClean=true`，开关保持开启；之后每次手动/自动清理都会实际执行深度清理。


- 验证失败：配置保持 `DeepClean=false`，开关保持关闭，并用红色提示原因（如“深度清理未生效，已保持关闭：当前环境未授予所需权限”），不会留“假开启”状态。


- “深度清理前提”开关（位于深度清理下方）一键配置前提：管理员权限、当前进程 `SeProfileSingleProcessPrivilege` 特权、登录时高权限计划任务 `LIClearDeepClean`（`--minimized --elevated`）；若需要提权会通过 UAC 重启并带 `--prepare-deep` 自动继续。打开时立即验证一次真实深度清理；配置或验证失败时 `DeepPrerequisites` 保持 `false` 并提示原因。若在非管理员下打开“深度清理”，程序会先检查/准备前提，前提通过后再启用深度清理；若本机已由登录计划任务以管理员启动，则无需再次提权。


- 每次清理前会再次验证深度清理；若深度清理失败，会自动把 `DeepClean` 和 `DeepPrerequisites` 置回 `false`、撤销当前进程特权并删除计划任务，同时回退为本次标准清理结果，日志与提示写明原因。


- 释放量按“清理前后可用物理内存差值”估算，可能受系统瞬时活动影响，这是估算值。


- 若调用返回 `STATUS_PRIVILEGE_NOT_HELD(0xC0000061)` / `ACCESS_DENIED(0xC0000022)`，映射为“当前环境未授予所需权限”。





### 5. 清理时结束未排除程序（可选，默认关闭）





- 开关位于设置页“清理时结束未排除程序”，默认关闭；开启前弹出确认框说明未保存工作可能丢失，默认按钮为“否”。关闭时立即恢复为纯工作集清理。


- 开启后，手动清理与后台自动清理都会在统计时执行结束流程。是否允许结束由 `ProcessPolicy.ClassifyForKill` 与 `IsSafeKillTarget` 双重把关：


  1. 跳过程序自身、其它登录会话、`AlwaysProtected`（Windows 核心/关键系统程序、安全软件、虚拟化服务等）；


  2. 跳过用户排除名单、Windows 标记为 Critical 的进程；


  3. 只处理可执行文件路径非空且不在 `%WINDIR%`（Windows 目录）内的进程；


  4. 目标必须以 `PROCESS_TERMINATE` 打开并调用 `TerminateProcess`；失败、权限不足或进程已退出都计入“结束失败”并如实提示。


- 与标准清理不同，开启结束模式后前台程序、拥有可见窗口、最近 10 分钟使用过以及工作集很小的未排除普通程序都属于可结束对象（这正是“结束未排除程序”的含义）；系统/安全/关键保护优先级始终高于该模式。


- 概览页、清理结果提示、托盘气泡与日志会显示结束数量；日志新增 `结束=N`、`结束失败=M`、`结束模式=开/关`。





### 6. 界面





- 完全代码自绘（无 Designer/资源文件依赖），固定 960×636 逻辑像素并在 175% DPI 下验证；圆角区域在窗口句柄重建时会重新应用。


- 侧栏顶部品牌位为桌面应用图标 + “LI清 / 内存清理”，与主色统一。


- 所有控件都有直接命中区域；鼠标悬停/按下有状态反馈。


- 排除页使用 TextBox 原生输入并设置 Cue Banner；回车在 `KeyDown`、`ProcessDialogKey` 和 `ProcessCmdKey` 多路径兜底；右侧“正在运行的程序”每行显示真实程序图标（`PrivateExtractIcons`，缺失时回退字母徽章），提供“任务管理器 / 折叠分组”两种模式，8 行可见，支持滚轮滚动与滚动条；分组可展开/折叠，每个进程与分组都带 `应用 / 后台 / 系统 / 安全` 类别胶囊。


- 托盘图标与窗口图标来自内嵌 `app.ico`；托盘菜单为标准 `ContextMenuStrip`。


- 侧栏：左上角品牌位使用内嵌应用图标（与桌面/任务栏图标一致）；下方为 GitHub / QQ 主页链接卡片和“界面语言 中文 | EN”分段开关。切换语言会立即刷新当前页面、托盘菜单、输入框占位符和后续弹窗文案，并通过 `Language=zh|en` 保存在 `settings.ini`。


- 所有界面文案都通过 `Loc.cs` 的 `Loc.T(zh, en)` / `Loc.F(zh, en, args)` 获取；外部链接由 `OpenExternalLink()` 通过系统 ShellExecute 打开默认浏览器，失败时复制链接并弹出提示。





## 测试与验证记录（v2.4.0）





测试命令：`python tools/build.py --test`，结果 **193 passed, 0 failed**。新增 v2.2 断言：透明度夹紧、4 个可见风格、OnAccent、配置往返、锁定回退、镜像 URL/密码、版本号。





v2.4.0 界面与端到端手工/自动化验证（成品版解压后真实运行，175% DPI 1680×1113）：


- 透明度：拖动滑块到约 50% → `WindowOpacity=50`；拖到最左 → `0`；最右 → `100`。




- 更新页：显示蓝奏云链接和密码 `808w`；点击“打开备用下载”后剪贴板读出 `808w` 且浏览器打开下载页。


- 成品版与开源版均可正常编译打包。





历史（v2.1.0）：`python tools/build.py --test` 结果 172 passed, 0 failed。测试覆盖进程类别分类、安全软件/系统路径识别、结束安全门、`TerminatePid` 真实结束、配置往返、深度清理前提、工作集回收，以及中英文界面、主题/背景字段、四种界面风格与三种昼夜模式等配置/解析断言。





v1.4.2 调整：左上角品牌图案使用桌面应用图标，并移除侧栏右上角多余的图标；页面功能与 v1.4.1 保持一致。





v1.4.2 界面与交互手工验证（开发版 `dist/LI清.exe`，175% DPI，1680×1113 实际窗口）：





- 中文 / English 切换：点击侧栏“EN”后三个页面、托盘提示与页脚立即变为英文；`settings.ini` 写入 `Language=en`，结束进程重启后仍为英文；切回“中文”后写入 `Language=zh`。已截图核对中文与英文两套界面均无文字截断（修复了侧栏副标题、`Manage`、`Exclude` 按钮、空状态和设置页管理员说明的英文溢出）。


- 侧栏：GitHub / QQ 主页卡片显示图标、名称、账号与箭头；左上角品牌图案使用与桌面图标一致的应用图标，侧栏右上角不再显示图标，v1.4.2 已截图核对；点击 GitHub、QQ 主页卡片均未触发失败提示（通过系统默认浏览器打开链接，失败兜底为复制链接 + 提示）。


- 既有的 v1.3 交互（双模式运行列表、类别胶囊、分组展开、清理时结束未排除程序的确认开关与安全门）未回退，策略单元测试全部通过。


- v2.1 外观验证：四种界面风格（经典 / 液态玻璃 / 磨砂玻璃 / 极简）与三种昼夜模式（跟随系统 / 白天 / 夜晚）可切换并立即生效；配置保存并重启后保持；界面脚本已核对白昼/夜晚下的可读性与按钮对比度。





界面与端到端手工验证（开发版 `dist/LI清.exe`，175% DPI，1680×1113 实际窗口）：





- 运行程序栏双模式：平铺列表逐进程显示真实图标、`应用/后台` 类别胶囊、PID 与内存，滚动条与 `1-8 / 41` 范围提示正常；切换到“折叠分组”后同一程序合并显示进程数与总内存（如 `chrome · 13 个进程 · 2.42 GB`），点箭头展开后的子进程同样带图标、类别胶囊、PID 与内存，再次点击可折叠；分组类别在任一成员为可见窗口应用时显示为“应用”。


- 保护展示：`conhost` 显示“系统”类别与灰色不可点击的“受保护”按钮；系统核心与安全软件不提供排除/结束入口。


- 设置页与结束模式开关：新增“清理时结束未排除程序”行；点击开关弹出确认框（标题“结束未排除程序”，默认“否”）；选“否”配置不变，选“是”写入 `KillNonExcluded=true` 并提示保护说明；再次点击可关闭。概览页在结束模式开启时同步显示“结束未排除程序，关键程序受保护”和对应页脚说明。


- 深度清理前提：在受限沙盒点击前提开关后 `DeepPrerequisites=false`，提示“当前环境未授予所需权限”，开关保持关闭；打开深度清理同样失败保持关闭，不会假开启。


- 打开数据目录：ShellExecute 目录优先、Explorer 回退；本次受限沙盒点击无错误弹窗、程序无异常。


- 其它既有交互保持：自动清理开关、排除名单增删、运行列表真实图标、托盘常驻/单实例唤起/退出均通过。





测试边界说明：





- 为避免测试时关闭开发机上正在使用的浏览器、编辑器等程序，本次没有在真实桌面批量执行“结束全部未排除程序”的端到端操作；该路径通过策略单元测试、`TerminatePid` 自建测试进程集成测试以及设置页确认流程验证。该模式默认关闭，开启前会再次确认。


- 深度清理及前提配置在受限命令行沙盒中会因无法写注册表/计划任务或调用 `NtSetSystemInformation`（`0xC0000061`）而失败，因此验证了“失败保持关闭”的路径；真实管理员桌面验证通过后才保持开启。








## 已知边界与注意





- 仅支持 Windows 10/11 x64；`IsProcessCritical`、`NtSetSystemInformation` 均依赖这些系统版本。


- 仅释放工作集/备用列表，不是增加物理内存；报告数字为估算，不应作为性能评测依据。


- “可见窗口程序”的判定为：`IsWindowVisible && !IsIconic && 无 owner && 非 toolwindow && 未 cloak && 标题非空`。标准清理下最小化或隐藏到托盘的程序在无其他保护条件时会被视为后台并回收空闲工作集；回收工作集不会结束进程或丢失数据。


- “清理时结束未排除程序”默认关闭。开启后，未加入排除名单且不属于上述系统/安全/关键保护的普通程序会被**真正结束**，可能丢失未保存内容；不需要此功能时请保持开关关闭。保护判断基于已知系统/安全进程名称、Critical 标记、Windows 目录及会话/用户隔离，不会保证识别所有第三方插件的未知风险，请先保存工作。


- 深度清理及其前提配置需要管理员权限、UAC 确认及系统策略允许（允许创建高权限登录计划任务）；若打开开关时提示失败，两个开关都会保持关闭，原因见提示与日志。


- 修改目录后请重新开关一次开机自动启动，以更新 HKCU Run 及登录计划任务中的 exe 路径。


- 图标提取失败（权限受限、无图标资源等）时显示字母徽章，不影响程序列表和排除操作；系统图标提取依赖 `shell32.dll`。


- “界面语言”只切换程序界面文案；程序名、进程名、用户名与系统返回的内容保持原样。语言设置保存于 `settings.ini` 的 `Language=zh|en`。


- 点击 GitHub / QQ 主页卡片会用系统默认浏览器打开对应网页（本程序自身不主动联网）；若默认浏览器调用失败，会把链接复制到剪贴板并提示。





## 许可与致谢





本项目按原样提供用于本次任务交付；无第三方依赖。图标与界面图标由内置 `tools/IconGen.cs` 程序化生成。





---





# English Documentation





## LI Qing (LI清) · LIClear





> A clean, lightweight Windows automatic memory cleanup tool. Designed for non-technical users: unzip and double-click to use.





![LI Qing icon](docs/screenshots/icon.png)





| Overview (Chinese) | Settings |


| --- | --- |


| ![Overview](docs/screenshots/overview.png) | ![Settings](docs/screenshots/settings.png) |


| Overview (English) | Settings (English) |


| ![Overview EN](docs/screenshots/overview-en.png) | ![Settings EN](docs/screenshots/settings-en.png) |





> The four UI styles and day/night modes in v2.1.0 can be switched under Settings → Appearance.







| --- | --- |












## LI Qing v2.4.0 — What's New (Full Edition only)

- **Fixed background image misalignment on resize**: background drawing now uses design coordinates (`UiTheme.DesignContentRect` + `UiTheme.CoverRect`); the image center-covers correctly at any window size without drifting.
- **Liquid / Frosted Glass greatly enhanced**: liquid glass gains a colored refraction halo, deep glass body, top gloss, bottom reflection, angled specular sweep and double rim; frosted glass gains a milky veil, ~3x denser grain, diagonal brushed streaks and an inner highlight rim.







- **Card-background opacity 0%–100%**: a slider under Settings → Appearance; applies instantly and saves (`WindowOpacity=`). 0% is ~10% opaque (minimum visible), 100% fully opaque.




- **Second download mirror (Lanzou Cloud)**: Settings → Update shows `https://wwbhj.lanzouu.com/ipMjs4k37bab` (password `808w`); clicking "Open mirror download" copies the password to the clipboard and opens the page.


- **Changelog**: `版本更新记录.md` (bilingual, per-edition, v1.0.0 → v2.4.0) is included in both packages.


- Version 2.4.0; the Full Edition has more features; the Open-source Edition only syncs version/docs and stays fully offline.





## LI Qing — Two Editions





- **Full Edition**: requirements 2+3+4+5+6 — online/manual update check, startup check toggle, download statistics, UI styles and day/night themes, background customization, first-run user notice, GitHub ★ Star reminder; since v2.4.0 also opacity, and the Lanzou mirror.


- **Open-source Edition**: requirement 3 only (GitHub ★ Star reminder); no online update, download statistics, UI style/theme/background customization, first-run notice or any Full-Edition-only feature; fully offline.





### v2.1.0 UI Styles and Day/Night Themes (Full Edition)





- Four UI styles: **Classic / Liquid Glass / Frosted Glass / Minimal**; the Open-source Edition keeps Classic.


- Three appearance modes: **Follow System / Light / Dark**. Follow System switches automatically when the Windows app theme changes.


- Five color presets (Teal / Ocean / Violet / Warm / Graphite), custom accent color and background image remain available. All pages adapt to both light and dark palettes and every UI style; changes apply immediately and are saved.


- **Open-source Edition**: requirement 3 only (GitHub ★ Star reminder); no online update check, download statistics, theme/background customization, or first-run notice — fully offline.


- Update and statistics endpoints are configured at release time or via `LIQING_REPO`, `LIQING_UPDATE_FEED`, `LIQING_STATS_URL`; when unconfigured the UI explicitly says so.





### Features





- **One-click cleanup**: by default, only trims idle working sets of background processes (`EmptyWorkingSet`); it does not end processes or delete files. The optional "Close non-excluded programs when cleaning" mode is off by default and asks for confirmation before being enabled.


- **Automatic cleanup**: enabled by default, every 15 minutes; selectable 5 / 15 / 30 / 60 minutes. The next cleanup time and the last result are shown in the window.


- **Sidebar links**: two cards in the left sidebar — `GitHub` (@LI2476, https://github.com/LI2476/LI-QING) and `QQ Profile` (QQ 2476540341, https://user.qzone.qq.com/2476540341). Clicking opens the link in the default browser; if it cannot be opened, the link is copied to the clipboard and a notice is shown.


- **Chinese / English UI switch**: the "Language 中文 | EN" switch in the left sidebar immediately switches all pages, tray menus, confirmation dialogs and toast messages. The choice is saved in the configuration (`Language=zh|en`) and restored on the next launch. The application name "LI清" and process name stay unchanged.


- **Exclusions**:


  - Enter a program name manually (`.exe` and letter case are ignored; a full pasted path is also accepted).


  - Add any item from the "Running programs" list with one click (`+ Exclude`), and remove it at any time (`Remove`).


  - "Running programs" shows **real program icons** (extracted from the process EXE; falls back to a letter badge when missing; icon cache limited to 240 entries). Two view modes are available: **Task Manager** (each process separately, with PID and memory, like Windows Task Manager) and **Grouped** (all processes of the same program are merged, showing process count and total memory; click the arrow to expand or collapse). Every row and group carries a category chip: `App` / `Background` / `System` / `Security`.


  - The right list shows **8 rows at a time** and supports the mouse wheel and a scrollbar. It lists all normal processes in the current user session (excluding this tool itself) — no 8-item or 120-item cap. Protected system or security rows show a gray "Protected" button; they cannot be added to the exclusion list and will never be ended.


- **Close non-excluded programs when cleaning (optional, off by default)**: a switch in Settings; enabling it shows a confirmation dialog. After that, both manual and automatic cleanup end normal, non-excluded programs in the current user session and report the number ended. The tool itself, other logon sessions, Windows critical/system processes, programs in the Windows system directory, security software, virtualization services and excluded programs are always skipped. In this mode, normal foreground/visible-window/recently-active/small processes become eligible to be ended. Failures are counted and reported — never silently ignored.


- **Automatic protection of in-use and important processes**:


  - The current foreground program; programs used within the last 10 minutes; programs with visible windows;


  - Windows core/critical processes, security software, virtualization services;


  - Processes of other logon sessions; background processes with a working set below 16 MB;


  - Processes marked Critical by Windows; the tool itself; the user exclusion list.


- **Deep clean (the switch must genuinely take effect)**: enabling the switch immediately runs a real verification cleanup (clearing the Windows standby memory cache via `NtSetSystemInformation` / `MemoryPurgeStandbyList` + `SeProfileSingleProcessPrivilege`). The switch stays on only after successful verification; every cleanup after that includes deep clean. On failure, the switch stays off and the reason is shown — a switch never appears on while doing nothing. Non-administrators are guided through UAC to restart as administrator.


- **Deep-clean prerequisites (one-click setup)**: the "Deep clean prerequisites" switch sits next to Deep clean in Settings. Enabling it prepares what is needed: restarts as administrator through UAC when required, enables `SeProfileSingleProcessPrivilege`, and creates/updates an elevated logon scheduled task (`LIClearDeepClean`, launched with `--minimized --elevated`). It then immediately verifies a real deep clean. It stays on only when setup and verification succeed; on failure it stays off and reports the reason. Turning it off revokes the privilege for the current process and deletes the scheduled task. During later cleanups, if deep clean stops working, both Deep clean and Deep clean prerequisites turn off automatically and cleanup falls back to standard mode.


- **Open data folder (error fix)**: opens the configuration/log folder via ShellExecute first, with `%WINDIR%\explorer.exe` as a fallback. If folder creation or launching Explorer fails, the app does not crash; it copies the real path to the clipboard and shows a notice. This fixes the earlier issue where Explorer reported an error when the folder could not be created.


- **Tray residency**: closing/minimizing to the tray keeps the app running in the background. Tray right-click menu: Open Window / Clean Now / Auto Clean / Exit. Single instance: launching the EXE again brings up the existing window.


- **Start with Windows**: writes an HKCU Run entry (value name `LIClear`, with `--minimized`) so it starts silently in the tray after sign-in. When Deep clean prerequisites is on, the elevated logon scheduled task (`LIClearDeepClean`) also starts it so automatic background cleaning can perform deep clean.


- **Low overhead**: one lightweight 1-second timer while idle; no UI repaint while the window is hidden; about 45 MB working set while idle; no .NET installation required, no external dependencies; the open-source edition has no size constraint.


- **DPI aware**: crisp rendering on Windows 10/11 high-DPI displays (verified at 175% scaling); fixed 960×636 logical window, borderless with rounded corners and draggable.


- **Configuration resilience**: missing or damaged configuration safely falls back to defaults; saves use a temporary-file replacement; cleanup runs off the UI thread so the window stays responsive.


- **Privacy**: the full edition contacts only the configured update/statistics endpoints when auto-check is on, when the user checks manually, or refreshes download statistics; it uploads no personal data. The open-source edition is fully offline. Logs only record time, mode, counts, freed memory and duration.





### Branding & Icon





- The top-left brand position uses the desktop application icon; the sidebar has no extra icon at the top-right; the application is named **LI清**.


- The icon is generated programmatically by `tools/IconGen.cs`: teal rounded-square background, a white RAM module with gold contacts, a dark-green `清` on the module and cleaning bubbles below, plus an amber `LI` badge at the top-left — combining a RAM stick and the "清" (clean) meaning.


- The lower sidebar provides GitHub / QQ profile cards and the "Language 中文 | EN" segmented switch.





### Requirements





- Windows 10 / Windows 11 x64 (uses the system-bundled .NET Framework 4.8, included in Windows 10/11).


- Builds use the .NET Framework 4.x `csc.exe` (C# 5 syntax), so no .NET SDK is needed.


- The application manifest is `asInvoker`: it starts with normal privileges; deep clean asks to restart as administrator from Settings (ShellExecute `runas`).





### Quick Start





Ready-to-use: unzip `dist/LI清_成品版_v2.4.0.zip` (Full Edition) or `dist/LI清_开源版_v2.4.0.zip` (Open-source Edition) and double-click `LI清.exe` inside the matching folder. See the manual included in the package.





Development and build:





```powershell


python tools/build.py --test                  # compile and run all 193 tests


python tools/build.py --edition full          # build Full Edition and dist/LI清_成品版_v2.4.0.zip


python tools/build.py --edition oss           # build Open-source Edition and dist/LI清_开源版_v2.4.0.zip


python tools/build.py --no-package --edition full # compile only the development EXE dist/LI清.exe


```





The default compiler path is `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe`.





### Project Structure





```


LI清项目/


├─ src/                     # C# 5 WinForms source (no Designer files; all custom-drawn)


│  ├─ Program.cs            # entry point, single instance, startup arguments, exception handling


│  ├─ MainForm.cs           # window, tray, timers, input, hit-testing, state flow


│  ├─ MainForm.Paint.cs     # shared drawing (sidebar, headers, buttons, toggles, toast)


│  ├─ MainForm.Overview.cs  # Overview page


│  ├─ MainForm.Exclusions.cs# Exclusions page


│  ├─ MainForm.Settings.cs  # Settings page (close mode, deep clean verification, prerequisites & elevation, data folder)


│  ├─ UiTheme.cs            # colors, fonts, rounded rectangles, gradient arcs and drawing helpers


│  ├─ Icons.cs              # vector icons


│  ├─ ProcessPolicy.cs      # cleanup policy: exclusions, active apps, critical-process classification (pure logic)


│  ├─ Cleaner.cs            # process enumeration, EmptyWorkingSet, TerminateProcess mode, deep clean, running-app grouping


│  ├─ Native.cs             # Win32/NTDLL P/Invoke


│  ├─ AppConfig.cs          # configuration storage, legacy migration, startup management, formatting helpers


│  ├─ Loc.cs                # Chinese/English strings and language state (Loc.T / Loc.F)


│  ├─ CleanLog.cs           # cleanup log and rotation


│  ├─ ThemeManager.cs       # themes/styles/appearance/opacity rules




│  ├─ UpdateService.cs      # update check and download statistics (Full Edition)


│  ├─ MainForm.V2.cs        # appearance application, opacity


│  ├─ MainForm.V2.Settings.cs # appearance/update page drawing and hit layout


│  ├─ AssemblyInfo.cs       # version 2.4.0.0


│  └─ app.manifest          # asInvoker + DPI aware + Windows 10/11 support declarations


├─ tests/RunTests.cs        # 148 tests + real working-set trimming/termination integration tests


├─ assets/app.ico           # application icon (generated by tools/IconGen.cs)


├─ tools/build.py           # compile, test and package script






├─ 版本更新记录.md          # per-version changelog split by edition


├─ tools/IconGen.cs         # icon generator (RAM + 清 + LI)


├─ docs/screenshots/        # real runtime screenshots and icon preview


├─ dist/                    # release folder and zip package


├─ 使用说明.txt             # end-user guide (Chinese + English)


└─ README.md


```





### Key Design





#### 1. Cleanup policy (`ProcessPolicy.cs`)





Skip order inside `Classify(facts, exclusions, foregroundName, recentActive, sessionId, now)`:





1. `Self` — this process;


2. `OtherSession` — processes of other Windows logon sessions;


3. `AlwaysProtected` — critical system processes, security software, virtualization services;


4. `UserExcluded` — manual exclusion list (case-insensitive, `.exe` ignored);


5. `Foreground` — foreground process at the start of cleanup;


6. `RecentActive` — processes in the foreground within the last 10 minutes;


7. `VisibleWindow` — a non-minimized, non-cloaked, titled top-level window found by `EnumWindows`;


8. `Critical` — `IsProcessCritical` is true;


9. `Small` — working set below 16 MB;


10. anything else is eligible for working-set trimming.





Cleanup performs a cheap classification first, and re-checks the live foreground program name immediately before calling `TrimPid` so switching to a program during cleanup is respected. In standard mode `TrimPid` only calls `EmptyWorkingSet` and never calls `TerminateProcess`.





#### 2. Automatic cleanup and state





- The UI timer ticks every second: memory is refreshed and the page repainted only while Overview is visible; no useless repainting when hidden in the tray or on other pages.


- When `nextAutoLocal` is due and `AutoClean` is on, background cleanup starts; the `cleaning` flag prevents manual/automatic re-entry; the next time is reset afterward.


- When the foreground window handle changes, both the old and new process names are recorded in the recent-active table (kept per name for 10 minutes); expired entries are pruned every 2 minutes.


- Cleanup runs on a background thread; the result returns to the UI thread to save settings, write the log, update the tray balloon and refresh the window.





#### 3. Storage and compatibility





- Configuration is stored in `%APPDATA%\LI清`; if that location is not writable, the app switches to `data\` next to the executable — works in portable and restricted environments.


- On first launch, exclusions and other settings saved by earlier versions are imported automatically (if present).


- `clean.log` rotates to `.old` when it exceeds 256 KB.


- Invalid booleans, intervals and exclusions in the configuration are handled field by field with safe defaults.


- `ConfigStore.SaveTo` uses `.tmp` + `File.Replace` (falling back to `File.Copy`), avoiding half-written configuration files.





#### 4. Deep clean and prerequisites (must genuinely take effect)





- Enabling "Deep clean" first runs a **real** verification (`NtSetSystemInformation(SystemMemoryListInformation=80, MemoryPurgeStandbyList=4)`). Non-administrators restart through UAC and return to Settings automatically.


- Verification succeeds: `DeepClean=true` is saved and the switch stays on; every later manual/automatic cleanup actually performs deep clean.


- Verification fails: `DeepClean=false` stays saved, the switch stays off, and a red notice explains why (e.g. "Deep clean did not take effect and remains off: the current environment does not grant the required privilege"). A false "on" state is never left behind.


- The "Deep clean prerequisites" switch (under Deep clean) configures all prerequisites with one click: administrator rights, `SeProfileSingleProcessPrivilege` for the current process, and the elevated logon scheduled task `LIClearDeepClean` (`--minimized --elevated`). If elevation is needed, the app restarts through UAC with `--prepare-deep` and continues automatically. Enabling it immediately verifies a real deep clean; if setup or verification fails, `DeepPrerequisites` stays `false` and the reason is shown. Enabling "Deep clean" without administrator rights checks/prepares the prerequisites first. If the app was already launched elevated by the logon task, no extra elevation is needed.


- Deep clean is verified again before every cleanup. If it fails, `DeepClean` and `DeepPrerequisites` are automatically reset to `false`, the current process privilege is revoked, the scheduled task is removed, and the result falls back to standard cleaning; the log and notice explain why.


- Freed memory is estimated from the change in available physical memory before and after cleanup; transient system activity can affect the number.


- `STATUS_PRIVILEGE_NOT_HELD (0xC0000061)` / `ACCESS_DENIED (0xC0000022)` map to "the current environment does not grant the required privilege".





#### 5. Close non-excluded programs when cleaning (optional, off by default)





- The switch is in Settings ("Close non-excluded programs when cleaning"), off by default; enabling it shows a confirmation warning that unsaved work may be lost, with "No" as the default button. Turning it off immediately restores working-set-only cleanup.


- When on, both manual and automatic cleanup run the termination path during cleanup. Whether a process may be ended is guarded by both `ProcessPolicy.ClassifyForKill` and `IsSafeKillTarget`:


  1. skip the tool itself, other logon sessions, and `AlwaysProtected` (Windows core/critical system, security software, virtualization services, etc.);


  2. skip the user exclusion list and processes marked Critical by Windows;


  3. process only processes with a non-empty executable path outside `%WINDIR%`;


  4. open the target with `PROCESS_TERMINATE` and call `TerminateProcess`; failures, denied access and already-exited processes are counted as termination failures and reported honestly.


- Unlike standard cleanup, foreground, visible-window, recently-used (10 minutes) and small non-excluded normal programs are all eligible for termination in this mode (that is the meaning of "close non-excluded programs"). System/security/critical protection always takes priority over this mode.


- The Overview page, cleanup result notice, tray balloon and log show the number ended; the log adds `结束=N`, `结束失败=M`, `结束模式=开/关` (ended / failed / mode fields).





#### 6. Interface





- Fully code-drawn (no Designer files or resource dependencies); fixed 960×636 logical pixels, verified at 175% DPI; the rounded region is reapplied whenever the window handle is recreated.


- The top-left sidebar brand position shows the desktop app icon + "LI清 / 内存清理" (Memory Care in English), consistent with the main color scheme.


- Every control has a direct hit area; hover and pressed states give visual feedback.


- The Exclusions page uses a native TextBox with a cue banner; Enter is handled through `KeyDown`, `ProcessDialogKey` and `ProcessCmdKey` fallbacks. Each row in "Running programs" shows the real program icon (`PrivateExtractIcons`, letter badge fallback), with "Task Manager / Grouped" modes, 8 visible rows, wheel scrolling and a scrollbar. Groups expand/collapse; every process and group has an `App / Background / System / Security` category chip.


- The tray icon and window icon come from the embedded `app.ico`; the tray menu is a standard `ContextMenuStrip`.


- Sidebar: the top-left brand position uses the desktop app icon (same as desktop/taskbar); below are the GitHub / QQ profile link cards and the "Language 中文 | EN" segmented switch. Switching the language immediately refreshes the current page, tray menu, input cue text and subsequent dialogs, and is saved via `Language=zh|en` in `settings.ini`.


- All UI text goes through `Loc.T(zh, en)` / `Loc.F(zh, en, args)` in `Loc.cs`. External links open in the default browser through ShellExecute in `OpenExternalLink()`; on failure the link is copied to the clipboard with a notice.





### Testing and Validation (v2.4.0)





Test command: `python tools/build.py --test` — result: **193 passed, 0 failed** (new v2.2 assertions: opacity clamping, 4 visible styles, OnAccent, config round-trip, mirror URL/password, version; plus earlier coverage of process category classification, security/system path detection, termination safety gate, real `TerminatePid`, configuration round-trips, deep-clean prerequisites, working-set trimming, Chinese/English settings, and UI styles/day-night appearance modes).





v2.4.0 UI and end-to-end manual/automated verification (extracted Full Edition, 175% DPI, 1680×1113): dragging the opacity slider to ~50% saves `WindowOpacity=50`, far left → `0`, far right → `100`; the Update page shows the Lanzou link and `808w`, and "Open mirror download" leaves `808w` on the clipboard and opens the page; both editions build and package normally.





v1.4.2 change: the top-left brand position uses the desktop app icon, and the redundant top-right sidebar icon has been removed; all page features remain the same as v1.4.1.





Manual UI and interaction checks for v1.4.2 (development build `dist/LI清.exe`, 175% DPI, actual window 1680×1113):





- Chinese / English switching: clicking "EN" in the sidebar immediately switches all three pages, tray tip and footer to English; `settings.ini` records `Language=en` and remains English after exiting and restarting; switching back writes `Language=zh`. Screenshots confirmed no clipped text in both Chinese and English UIs (English overflow in the sidebar subtitle, `Manage`, `Exclude`, empty state and administrator description were fixed).


- Sidebar: GitHub / QQ profile cards show icon, name, account and arrow; the top-left brand uses the desktop app icon and the top-right sidebar icon is gone (screenshots checked for v1.4.2); clicking GitHub and QQ cards produced no failure notice (opens in the default browser; fallback copies the link and shows a notice).


- Existing v1.3 interactions (dual-mode running list, category chips, group expansion, the close-non-excluded-programs confirmation switch and safety gate) are intact; policy tests all pass.


- v2.1 appearance checks: all four UI styles (Classic / Liquid Glass / Frosted Glass / Minimal) and three appearance modes (Follow System / Light / Dark) switch instantly, persist across restarts, and remain readable in both light and dark palettes.


- Other earlier checks remain valid: automatic-cleanup switch, exclusion add/remove, real running-list icons, tray residency / single-instance wake-up / exit; deep-clean prerequisites keep both switches off with a permission notice in a restricted sandbox; opening the data folder uses ShellExecute with Explorer fallback and shows no error dialog in the restricted sandbox.


- Test boundaries: to avoid closing the browser/editor in use on the development machine, the "close all non-excluded programs" operation was not run as a mass end-to-end action on the real desktop; that path is covered by policy unit tests, the self-spawned `TerminatePid` integration test and the Settings confirmation flow. This mode is off by default and confirms again before enabling. Deep clean and prerequisites require administrator rights, UAC and permissive system policy; an environment without them verifies the "stays off on failure" path.








### Known Limits and Notes





- Windows 10/11 x64 only; `IsProcessCritical` and `NtSetSystemInformation` depend on these versions.


- Only trims working sets / standby lists; it does not add physical memory. Reported amounts are estimates, not a benchmark.


- "Visible-window program" means: `IsWindowVisible && !IsIconic && no owner && not toolwindow && not cloaked && non-empty title`. Under standard cleanup, minimized or tray-hidden programs without other protection are treated as background and their idle working sets may be trimmed; trimming never ends a process or loses data.


- "Close non-excluded programs when cleaning" is off by default. When enabled, normal programs that are not excluded and not covered by system/security/critical protection are **really ended**, which may lose unsaved work. Keep it off when you do not need it. Protection uses known system/security process names, Critical flags, the Windows directory and session/user isolation; unknown risks from third-party plugins cannot be fully identified — save your work first.


- Deep clean and prerequisites need administrator rights, UAC confirmation and system policy that allows creating an elevated logon scheduled task; if enabling fails, both switches stay off and the reason is shown in notices and the log.


- After moving the program folder, toggle "Start with Windows" once so the HKCU Run entry and logon scheduled task are updated with the new EXE path.


- If icon extraction fails (permission, no icon resource), a letter badge is shown; this does not affect the list or exclusion operations. System icon extraction relies on `shell32.dll`.


- "Interface language" only switches the UI text; program/process/user names and system-returned content remain as-is. The language is stored as `Language=zh|en` in `settings.ini`.


- Clicking GitHub / QQ profile cards opens the corresponding page in the system default browser (the app itself does not access the network); if the default browser fails, the link is copied to the clipboard with a notice.





### License and Acknowledgements





Provided as-is for this delivery; no third-party dependencies. The application icon and UI vector icons are generated programmatically by `tools/IconGen.cs`.


