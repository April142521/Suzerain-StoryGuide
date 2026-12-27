# Suzerain-StoryGuide · 《宗主国》小说沉浸完美线引导与反违心护航 Mod

> **BepInEx 6 (Unity 6 IL2CPP) Mod for *Suzerain* 4.00 (`db 91`) — Base Game (Sordland) & *Kingdom of Rizia* DLC**

专为**想把《宗主国》当互动政治小说轻松读完、一周目一次打出心仪完美结局**的玩家打造：  
拒绝满屏剧透的数值长条，也告别为了凑数值被迫照攻略选“违心选项”的煎熬。

---

## ✨ 核心特性 (Features)

1. **纯净小说模式 · 精准前置星标（不打扰日常闲聊）**
   - 普通人设/寒暄选项保持原样不加任何干扰；
   - 仅在**关键剧情分叉、法案签署、王室法令、决策面板与致命雷区**前，添加一行简洁不剧透的彩色徽章：
     - **`[完美线推荐·...]`**（金色）：契合完美路线的核心必选
     - **`[推荐·...]`**（绿色）：正向加分、清廉拒绝腐败或优质备选
     - **`[谨慎·...]`**（橙色）：易激化矛盾、腐败丑闻交易或偏离主线
     - **`[避坑·...]`**（红色）：触发核战、政变、弹劾、行贿受贿、离婚或破坏和平线的致命雷区
     - **`[利好·...]` / `[权衡·...]` / `[扣分·...]`**（智能数值感知，可在 `F6` 三档切换：**全部加减点** / **仅大额增减** / **仅主线**）：默认连 `+1 莫妮卡好感` 这类单项加点也会清晰标出最优项，彻底免按 `F8`，同时保持纯零影响闲聊干干净净
2. **双引擎实时识别（精选节点库 + 实时剧情图 BFS 扫描）**
   - 直接读取运行时 `VeinsRuntimeManager._allNodes` 剧情流图进行前向扫描，即使部分未收录在静态索引里的关键节点（如本体修宪条文起草、战情室二阶段直取索恩堡、里齐亚海滩和平大一统等），也能实时识别并精准标注；
   - 独立安装即可完整运行；若已安装 [Suzerain-Hajimi-ZH](https://github.com/FEOH333/Suzerain-Hajimi-ZH) 汉化整合包，会自动读取其 `choice_effects.json` 作为补充索引。
3. **「反违心兜底护航引擎」 (Anti-Regret Safety Net)**
   - 仅在进入正式回合（Turn ≥ 1）后温和生效，**绝不干预序章自由捏出身**；
   - 当你顺着角色扮演心情选了非功利选项时，后台自动温和托底预算/民意/好感与外交筹码，并免疫军事政变、议会弹劾、阅兵遇刺、核战与全国革命：
     - **索德兰**：政府预算下限托底在 `3`（杜绝债务危机与贸易战，且绝不误触 `≥ 8` 的黑色星期二），保障经济、民意、布尔德好感、家庭和睦与低动荡；
     - **里齐亚**：托底权威/预算/能源、民意与生活水平、托拉斯/阿扎罗/萨宗三大家族关系、提图斯忠诚以及四国谈判力与齐勒公投势力。
4. **局内中文悬浮控制面板（`F6`）**
   - 可拖拽、自适应分辨率的深蓝鎏金面板，实时展示：当前战役与绑定路线、核心数值快照、**7 项完美线里程碑进度（`[已达成]` / `[待推进]`）**、三大功能实时开关、**一键补足核心资源**按钮及最近兜底记录。
5. **与「天眼通 (`ChoiceEffects`)」100% 零冲突共存**
   - 原版 `ChoiceEffects` 仅读写文本后缀，本 Mod 严格只读写富文本前缀（`PrefixOverlayTracker`），两者可随时通过热键独立开关或同屏共存，永不串字。

---

## 🗺️ 内置双战役完美线蓝图

### 1. 本体 · 索德兰（Sordland）
**民主改革家 + 经济大复苏 + 布尔德民族和解 + 家庭和睦 + 卫国战争大胜伦堡**
- 走民主修宪、组建反腐警察（ACP）查守旧派、签民生与少数民族和解法案；
- 绝不加入 ATO / CSP 避开核战结局；
- 卫国战争必胜链路：增加军费 → 军队现代化 → 取消征兵 → 宪兵队留归军方 → 结盟阿格诺利亚/莱斯皮亚 → 一阶段伊奥塞夫钳形攻势 → 二阶段直捣索恩堡。

### 2. DLC · 里齐亚王国（Kingdom of Rizia）
**和平联姻大一统 + 和平收回齐勒 + 开明集权「罗穆斯大帝」+ 泛梅尔科帕联盟**
- 和平买断奥雷乌斯气田、绝不海军封锁或宣战、促成维娜与帕雷大公阿克塞尔联姻并争取保留托拉斯姓氏、和平并入里齐亚；
- 资助 ATA 协会并揭露莱斯皮亚幕后黑手，和平收回齐勒并划归中央帝国省直辖；
- 选绝对君主制、废除贵族行省私兵与行省警察、解散代表院、大力推进经济多元化与高福利黄金时代；
- 斡旋邻国关系，促成全员加入「泛梅尔科帕联盟」（Intermerkopum）。

---

## ⌨️ 局内快捷键 (Hotkeys)

| 快捷键 | 功能说明 |
| :---: | :--- |
| **`F6`** | 打开 / 关闭 **中文悬浮控制面板**（查看里程碑、数值快照、开关兜底、一键补资源） |
| **`F9`** | 一键隐藏 / 显示选项前的星标与避坑提示 |
| **`F8`** | （如安装了 `ChoiceEffects` 天眼通）按需呼出 / 隐藏详细数值后缀 |

配置文件位于 `BepInEx\config\SuzerainStoryGuide.cfg`，可自由修改默认热键与开关状态。

---

## 📦 安装方法 (Installation)

### 前置要求
- Steam 版 *Suzerain* `4.0.0.1.220`（`db 91`，Unity `6000.3.27f2` IL2CPP）
- 已安装 **BepInEx 6 (IL2CPP)**（如果你已安装 [Suzerain-Hajimi-ZH V6.2](https://github.com/FEOH333/Suzerain-Hajimi-ZH) 汉化整合包，BepInEx 6 已内置，无需额外配置）

### 安装步骤
1. 前往本仓库右侧 **[Releases](../../releases)** 下载最新的 `SuzerainStoryGuide-v1.1.1.zip`；
2. 将压缩包内的 `BepInEx` 文件夹直接解压覆盖到游戏根目录（如 `D:\steam\steamapps\common\Suzerain\`），确认文件路径为：
   ```text
   <游戏根目录>\BepInEx\plugins\SuzerainStoryGuide\SuzerainStoryGuide.dll
   ```
3. *(可选推荐)* 若已安装哈基米汉化整合包且希望默认保持纯净小说界面，可将 `BepInEx\config\ChoiceEffects.cfg` 中的 `Enabled = true` 改为 `Enabled = false`（局内仍可随时按 `F8` 临时开启）；
4. 通过 Steam 正常启动游戏即可。

### 卸载方法
直接删除 `<游戏根目录>\BepInEx\plugins\SuzerainStoryGuide\` 文件夹与 `BepInEx\config\SuzerainStoryGuide.cfg`，不影响汉化与游戏存档。

---

## 🛠️ 从源码编译 (Build from Source)

需要 **.NET 8 SDK**（项目目标框架 `net6.0`）以及已运行过一次生成 `BepInEx\interop\*.dll` 的 *Suzerain* 安装目录：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\build_and_deploy.ps1 -GameDir "D:\steam\steamapps\common\Suzerain" -PackZip
```

- 省略 `-SkipQuietChoiceEffects` 时会自动将 `ChoiceEffects.cfg` 设为默认静默；
- 加上 `-PackZip` 会在 `..\archives\` 下生成干净的发布压缩包（自动排除 `DEVLOG.md`）。

---

## 🙏 致谢与许可 (Credits & License)

- 致谢 [FEOH333/Suzerain-Hajimi-ZH](https://github.com/FEOH333/Suzerain-Hajimi-ZH) 团队出色的 4.00 文学精译与 BepInEx 6 `ChoiceEffects` 工程参考。
- 本项目基于 [MIT License](./LICENSE) 开源发布。

---

## English Summary

**Suzerain-StoryGuide** is a BepInEx 6 (IL2CPP) quality-of-life & story-guidance mod for **Suzerain 4.00 (`db 91`)** covering both **Sordland** (Democratic Reform + Economic Recovery + Rumburg War Victory) and **Kingdom of Rizia** (Peaceful Pales Marriage Unification + Peaceful Zille Return + Enlightened Absolutist "Romus the Great" + Intermerkopum). It adds clean, spoiler-free prefix badges only on key crossroads/traps via a hybrid curated + live `VeinsRuntimeManager` flow-graph scanner, includes a gentle **Anti-Regret Safety Net** (`Turn >= 1`) so you never have to make out-of-character choices just to hit stat thresholds, and provides an in-game **`F6`** dashboard (`F9` toggles badges). Fully compatible with `ChoiceEffects` (`F8`).
