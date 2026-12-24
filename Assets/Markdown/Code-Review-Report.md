# 生存割草原型｜代码审查报告

**审查日期：2026 年 12 月 24 日**  
**范围：** 当前工作区的玩法脚本、`StartScene` / `GamePlay` 场景、相关预制体和配置；只在需要核对调用行为时查看 QFramework 源码。  
**验证边界：** 本次是静态审查，没有运行 Play Mode、构建 WebGL 或做性能采样。以下区分已从源码确认的行为、条件触发的风险和改进建议。未修改玩法代码、场景或配置。

## 总结

这个项目已经不是把所有逻辑写在一个脚本里的原型：**武器配置、单局运行状态、攻击策略、奖励抽取、界面展示和敌人回收都有各自的职责。** 这些拆分值得保留。现在最容易出问题的地方不在单个模块，而在模块之间：**谁拥有暂停状态、资源加载失败时谁负责收尾、添加第二种敌人后刷怪规则还能不能按预期工作。** 下一轮应先解决这些实际边界，不必为了分层而重写项目。

## 一、做得好的地方

| 做得好 | 代码证据 | 为什么值得保留 |
| --- | --- | --- |
| **配置和运行状态分离** | [WeaponBase.cs](../Scripts/Equipment/Weapon/WeaponBase/WeaponBase.cs) 9–23 行从 `WeaponSO` 创建运行数据；[WeaponRumTime.cs](../Scripts/Equipment/Weapon/WeaponBase/WeaponRumTime.cs) 保存等级、伤害和冷却。 | 同一份武器资源可供多个角色和多局使用，局内升级不改原始配置。攻击时间通过参数传入，也方便独立测试。 |
| **攻击行为可以替换** | [AttackStrategyBase.cs](../Scripts/Equipment/Weapon/AttackStrategyBase.cs) 定义策略入口；[StraightLineAttack.cs](../Scripts/Equipment/Weapon/WeaponAttackStrategy/StraightLineAttack.cs) 12–18 行使用本次攻击的局部偏移，不修改共享策略。 | 想加扇形、圆形或其他攻击时，可以新增策略，不必往玩家控制器塞更多分支。共用直线攻击资源的武器也不会互相改变朝向。 |
| **奖励抽取有明确边界** | [EquipmentSystem.cs](../Scripts/Equipment/System/EquipmentSystem.cs) 26–44 行每次重建候选、排除满级装备、按实际数量无放回抽取；[RewardsPanel.cs](../Scripts/UI/RewardsPanel.cs) 32–39 行先关面板再回调。 | 解决了连续升级、候选不足和连点带来的常见问题。按钮不负责恢复时间，面板也不直接修改装备，这是清楚的职责边界。 |
| **对象池复用时处理了状态重置** | [EnemyPoolSystems.cs](../Scripts/Enemy/EnemyPoolSystems.cs) 47–53 行在复用对象激活前准备状态；[Enemy.cs](../Scripts/Enemy/Enemy.cs) 30–39、59–68 行重置血量、速度和攻击时间，用 `alive` 防止一次出场重复结算。 | 不只是把敌人隐藏再显示，而是明确区分“再次出生”和“同一只敌人继续活着”。新增中毒、减速等状态时也有明确的清理入口。 |
| **经验和 HUD 的生命周期处理合理** | [ExperiencePoints.cs](../Scripts/Player/Experoence/ExperiencePoints.cs) 16–22 行让拾取只成功一次；[ExperienceCommand.cs](../Scripts/Player/Experoence/ExperienceCommand.cs) 31–38 行保留溢出经验；[HUD.cs](../Scripts/UI/HUD.cs) 16–32 行在进场时同步，并随销毁注销两个监听。 | 避免了重复计算、重开后旧界面继续收事件，以及玩家必须再捡一颗才升级等问题。 |

## 二、做得不够好的地方，以及怎么改

### 1. 高优先｜暂停没有唯一的管理者，开面板失败时可能无法恢复

**证据：** [PlayerController.cs](../Scripts/Player/PlayerController.cs) 68–75、92–115 行先把时间设为 `0`，再打开死亡或奖励面板；恢复时间的逻辑分别在奖励回调、[DaethPanel.cs](../Art/Scripts/UI/DaethPanel.cs) 和[选角按钮](../Scripts/UI/PlayerSingle.cs)。[UIKitConfig.cs](../QFramework/Toolkits/UIKit/Scripts/UIKitConfig.cs) 41–53 行没有先判断返回的面板预制体是否为空就尝试实例化。

**影响：** 不是说当前面板绑定已经坏了，而是只要遇到面板资源加载失败、必需组件缺失，或奖励面板被关闭却未执行结算回调，游戏就可能保持暂停。将来加入设置菜单或慢动作，直接把全局时间恢复为 `1` 也可能覆盖别的系统的意图。

**建议：** 先用一个小型单局控制器统一管理 `Playing / Reward / Dead / Leaving` 几种状态，集中写入 `Time.timeScale`。面板只上报选择和返回意图。明确失败处理：奖励 UI 无法打开时记录错误并解除该次奖励暂停；死亡 UI 无法打开时提供返回菜单的兜底。先把失败路径做通，不必一开始就做通用状态机框架。

### 2. 高优先（如果要发布 WebGL）｜编辑器能加载资源，不代表浏览器也能加载

**证据：** [WebGL.cs](../Scripts/Core/WebGL.cs) 7–12 行调用 `ResKit.Init()`；项目内 [ResMgr.cs](../QFramework/Toolkits/ResKit/Scripts/Framework/ResMgr.cs) 127–157 行在非模拟模式下明确提示 WebGL 使用异步初始化。[选角控制器](../Scripts/UI/PlayerSelectController.cs) 16–27 行、[装备系统](../Scripts/Equipment/System/EquipmentSystem.cs) 15–23 行随后同步读取配置，并直接访问加载结果。

**影响：** 这是从项目本身能确认的发布风险，不是已经观察到的浏览器故障。若资源索引未就绪或包名配置错误，入口会表现为空引用，难以区分是资源没构建还是代码逻辑失败。

**建议：** 增加一个显式启动步骤，先等 `ResKit.InitAsync()` 和必需资源加载完，再开放开始按钮。对角色列表、武器目录和面板资源分别记录资源名与加载失败原因；随后做一次真实 WebGL 冒烟测试。若近期只在编辑器迭代，先补空结果检查和日志，不必马上改完整加载链。

### 3. 中优先｜选角面板反复打开时，加载器没有对应的回收

**证据：** [PlayerSelectController.cs](../Scripts/UI/PlayerSelectController.cs) 16–28 行每个面板实例调用 `ResLoader.Allocate()`，脚本没有对应的回收；[ResLoader.cs](../QFramework/Toolkits/ResKit/Scripts/Framework/ResLoader/ResLoader.cs) 的 `Recycle2Cache()` 负责归还加载器并释放其持有的资源引用。

**影响：** 反复打开、返回会不断创建持有资源引用的加载器；实际内存增量需要在目标环境测量。另一方面，角色立绘又被交给跨场景模型使用，不能简单地把面板销毁等同于立刻释放所有相关资源。

**建议：** 按用途确定所有权：只服务面板的资源随面板释放；角色配置和战斗还要用的立绘交给跨场景目录或单局资源持有者。在进入战斗和返回菜单后分别检查立绘引用，再用重复开关选角的测试检查引用数。

### 4. 中优先｜经验规则在控制器和 Command 之间分散，状态可以被随意写入

**证据：** [PlayerModel.cs](../Scripts/Player/PlayerModel.cs) 8–13 行公开等级、经验和门槛字段；[PlayerController.cs](../Scripts/Player/PlayerController.cs) 92–105 行判断是否升级；[ExperienceCommand.cs](../Scripts/Player/Experoence/ExperienceCommand.cs) 31–38 行无条件扣门槛、加等级。当前主流程传入的是有效数值，但 `LevelAdd` 本身不能阻止未达标调用或零门槛。比如门槛被写成 `0` 后，且没有候选奖励时，结算循环无法向前推进。

**建议：** 将“是否足够升级、门槛必须大于零、扣除经验与计算下一级门槛”放在同一个 `TryLevelUp` 入口。等级与经验对外只读，HUD 监听变更；玩家脚本只负责拾取并通知单局流程。有了这个入口，恰好达标、溢出、无奖励和无效输入都能用小型测试覆盖。

### 5. 中优先｜只有一种敌人时刷怪够用，但多敌种时规则不够明确

**证据：** [EnemySpwn.cs](../Scripts/Enemy/EnemySpwn.cs) 35–47 行每批按列表顺序各出一只，满员就提前返回；[EnemySO.cs](../Scripts/Enemy/EnemySO.cs) 有 `weight`，刷怪器没有使用它。[EnemyPoolSystems.cs](../Scripts/Enemy/EnemyPoolSystems.cs) 29–56 行用 `enemyID` 查池并在创建时捕获配置，重复 ID 会共用先创建的那份配置。另外，同一个 `maxCount` 同时作场上总上限与每种对象池的闲置缓存上限。当前[默认波次](../Config/Enemy/GenerateWaveSO.asset) 只有一个敌人配置，这些边界未必在普通体验中出现。

**影响：** 例如波次是 `A、B`，场上长时间只空出一个名额时，列表靠前的 A 可能一直吃掉名额，B 很少生成。新增怪物重复填写 ID 也可能表现为图、血量或技能与 Inspector 配置不一致。[Enemy.cs](../Scripts/Enemy/Enemy.cs) 42–46 行还把所有敌人的移动速度固定为 `2f`。

**建议：** 添加第二种敌人时明确规则：要么每个名额按权重抽，要么保证配额并轮换；若不做权重，先删掉或隐藏这个配置。校验敌人 ID、波次起止和配置引用，分开命名 `maxActiveEnemies` 与 `maxInactivePerType`；不同敌人确实要有速度差时，再把移动速度移进 `EnemySO`。

### 6. 中优先｜近战冷却从出场就开始，不从进入攻击范围开始

**证据：** [Enemy.cs](../Scripts/Enemy/Enemy.cs) 49–56 行先花掉一次冷却，再调用 [NormalAttack.cs](../Scripts/Enemy/EnemyAttack/NormalAttack.cs) 9–14 行查找玩家；玩家不在范围内也会等下一轮。

**影响：** 如果设计就是周期性挥击，这个实现没问题；如果希望贴近后按固定节奏攻击，接触时的第一击会因出场时钟而早晚不一。这里应先确认玩法，不应直接改成“每次查询命中才更新冷却”，否则远处每只敌人可能会每帧做一次物理查询。

**建议：** 若要接触后攻击，先用距离平方做低成本筛选，进入范围再进行碰撞检测并消耗冷却。测试“远处不扣血、首次进范围、持续接触、离开后回到范围”四种情况。

### 7. 低优先｜先测性能，再处理分配和命名

- **性能观察点：** [StraightLineAttack.cs](../Scripts/Equipment/Weapon/WeaponAttackStrategy/StraightLineAttack.cs) 17–20 行每次攻击取回碰撞体数组、未限制敌人层；[Enemy.cs](../Scripts/Enemy/Enemy.cs) 65–68 行每次死亡单独实例化经验物。两处都可优化，但目前没有证据说明是帧率瓶颈。先用 Profiler 在接近 100 只敌人、叠加多把武器时测物理查询、GC 和经验物数量；有瓶颈再加敌人层、复用查询缓冲或池化经验球。
- **可维护性：** `EnemySpwn`、`WeaponRumTime`、`DaethPanel`、`Experoence` 等拼写不一致；HUD 还留有未读取的 `rewardPanel`，`PlayerCommand` 有空类。它们不优先于玩法问题，但会影响搜索和新人理解。逐步清理即可：重命名脚本时保留 `.meta`，改序列化字段时做迁移，并检查 UIKit 按面板类名查找资源的约定；不要批量替换后直接提交。

## 三、建议的后续顺序

| 顺序 | 先做什么 | 验收标准 |
| --- | --- | --- |
| **1** | 统一单局暂停与恢复；补资源缺失的错误提示和兜底。 | 故意让奖励面板或死亡面板加载失败，仍能继续或返回菜单；连续升级、死亡和重开没有残留暂停。 |
| **2** | 收拢经验规则和资源所有权；补最小自动回归。 | 项目内保留可重复运行的测试：恰好达标、经验溢出、连续奖励、候选为零、死亡后重开。增加一条 Play Mode 测试串起选角到重开；静态检查不能代替这条测试。 |
| **3** | 添加第二种敌人时再实现权重、波次配额和配置校验；用 Profiler 定位是否要优化。 | 同时在场上限设为 1 时，实际刷怪分布符合设计；重复 ID 和非法波次能在运行前发现。 |
| **发布前** | 完成 WebGL 异步启动并在浏览器测试真实资源包。若马上要发 WebGL，这项提前到第一步。 | 从加载页到选角、连续升级、死亡返回均可用；资源缺失时给出明确提示。 |

**只选一个改进的话：先统一单局暂停的所有权，再加一条覆盖“连续升级 → 死亡 → 重开”的 Play Mode 回归测试。** 这两项能同时保护本项目最重要的玩法路径和后续迭代。
