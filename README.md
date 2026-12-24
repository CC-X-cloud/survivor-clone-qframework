# 吸血鬼幸存者类生存割草原型

一个以 QFramework 组织的 2D 生存割草练习项目，用来实践角色选择、自动战斗、刷怪和局内成长。当前是基础玩法原型，已搭建从菜单、选角到战斗和升级选武器的流程。

## 打开项目

1. 用团结引擎 `2022.3.62f3c1` 打开仓库根目录，等待资源导入和脚本编译。编辑器版本以 [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt) 为准。
2. 打开 [StartScene](Assets/Scenes/StartScene.unity)，进入 Play Mode，点击开始并选择角色。选角会初始化角色数据和初始武器，然后加载 [GamePlay](Assets/Scenes/GamePlay.unity)。调试完整流程时从 `StartScene` 进入。
3. 用 **WASD** 或 **方向键** 移动和调整朝向。武器自动攻击。击杀敌人后拾取经验，升级时通过鼠标选择武器奖励。[输入配置](Assets/Input/PlayerInput.inputactions)

工程内含 QFramework 源码，使用 UIKit 打开面板、ResKit 加载配置。Input System、URP 和其他 Unity 依赖在 [manifest.json](Packages/manifest.json) 中声明。编辑器里如果角色列表或奖励面板加载不到，先检查 ResKit 的 `Simulation Mode` 以及相关资源的 AssetBundle 标记。

## 当前玩法流程

**开始菜单 → 选择角色 → 自动战斗与刷怪 → 击杀掉落经验 → 拾取经验并升级 → 选择武器 → 继续战斗**

- 选择角色会把角色数据写入 `PlayerModel`，并在 `EquipmentSystem` 中登记初始武器。
- `EnemySpwn` 读取波次列表，`EnemyPoolSystems` 按 `enemyID` 管理对象池。敌人出现后追向玩家，死亡时归还到所属对象池，并生成经验拾取物。
- `CombatController` 驱动已装备的武器。目前的 `StraightLineAttack` 根据玩家朝向做矩形范围检测。
- 拾取经验和升级通过 QFramework Command 更新 `PlayerModel`，HUD 监听事件刷新经验条。升级时暂停并打开武器奖励面板，选择后获得新武器或升级已有武器，然后恢复战斗。

## 代码与配置入口

| 要改的功能 | 入口 |
| --- | --- |
| QFramework 初始化 | [WebGL.cs](Assets/Scripts/Core/WebGL.cs) 注册 `PlayerModel` 和 `EquipmentSystem`，并初始化 ResKit。 |
| 角色选择与移动 | [角色配置](Assets/Config/PlayerConfig/PlayerConfigSO.asset) · [选角控制器](Assets/Scripts/UI/PlayerSelectController.cs) · [玩家控制器](Assets/Scripts/Player/PlayerController.cs) |
| 波次、怪物和出生位置 | [波次配置](Assets/Config/Enemy/GenerateWaveSO.asset) · [怪物示例](Assets/Config/Enemy/EnemyTest1.asset) · [刷怪器](Assets/Scripts/Enemy/EnemySpwn.cs) · [位置计算](Assets/Scripts/Enemy/GeneratePositCalculate.cs) |
| 敌人预制体和回收 | [敌人预制体](Assets/Art/Enemy/Enemy.prefab) · [对象池管理](Assets/Scripts/Enemy/EnemyPoolSystems.cs) · [敌人行为](Assets/Scripts/Enemy/Enemy.cs) |
| 武器数值和攻击策略 | [武器配置目录](Assets/Config/WeaponSO) · [装备系统](Assets/Scripts/Equipment/System/EquipmentSystem.cs) · [战斗控制器](Assets/Scripts/Combat/CombatController.cs) · [直线攻击](Assets/Scripts/Equipment/Weapon/WeaponAttackStrategy/StraightLineAttack.cs) |
| 经验条与升级奖励 | [经验命令](Assets/Scripts/Player/Experoence/ExperienceCommand.cs) · [HUD](Assets/Scripts/UI/HUD.cs) · [奖励列表](Assets/Scripts/UI/RewardsPanelBox.cs) · [奖励选项](Assets/Scripts/UI/RewardSingle.cs) |

在 Inspector 中修改 `GenerateWaveSO.asset` 的 `Wave Single SOs` 列表即可编辑波次。`WaveSingleSO` 是内嵌的可序列化结构体，每项保存开始时间、结束时间和 `EnemySO` 列表。`GamePlay` 场景中名为 `EnmySpwn` 的物体关联了该配置和当前共用的敌人预制体。

## 继续开发时优先检查

1. **刷怪计时与数量。** 当前波次条件读取 `Time.unscaledDeltaTime`，默认 `0～500` 配置会在几乎每帧尝试刷怪。先用本局累计时间判断波次，再决定每波触发一次还是按固定间隔持续刷怪。`maxCount` 目前既传给每个池作为空闲缓存上限，也用于刷怪前的在场总数检查。检查用的是 `>`，且一批生成之前只查一次。需要严格限制在场数时，应在每次 `Get()` 前判断是否已达到上限。[刷怪逻辑](Assets/Scripts/Enemy/EnemySpwn.cs)
2. **战斗数值与升级边界。** `WeaponBase` 在冷却检查之前写入 `lastAttackTime`，`StraightLineAttack` 仍使用固定伤害。拾取经验时目前先判断旧经验是否达标，再决定是否加上这次经验。先验证攻击间隔、伤害配置、刚好达标的升级，以及连续升级时奖励池的行为。[武器运行逻辑](Assets/Scripts/Equipment/Weapon/WeaponBase/WeaponBase.cs) · [玩家控制器](Assets/Scripts/Player/PlayerController.cs) · [装备系统](Assets/Scripts/Equipment/System/EquipmentSystem.cs)
3. **单局结束和重开。** `PlayerController.Injured()` 和 `Death()` 还留有空实现。补齐受伤、死亡、结算和重开时的状态重置后，再把角色配置中的速度接入移动逻辑。[玩家控制器](Assets/Scripts/Player/PlayerController.cs)
4. **发布前检查 WebGL。** 用 `StartScene` 和 `GamePlay` 验证构建，并检查 ResKit 的目标平台 AssetBundle。优先排查运行时脚本里对 `UnityEditor` 命名空间的引用。[场景列表](ProjectSettings/EditorBuildSettings.asset) · [玩家控制器](Assets/Scripts/Player/PlayerController.cs)

## 修改后的快速回归

- 从 `StartScene` 开始，确认可选角、进入战斗，并用 WASD 和方向键移动。
- 观察怪物生成、受击、死亡和再次出池，确认复用时血量和位置正确，场上数量符合预期。
- 拾取经验直到升级，确认经验条刷新、出现武器奖励、选完恢复战斗。连续升级一次，检查奖励能否继续选择。

## 许可证

项目根目录提供 [MIT License](LICENSE)。
