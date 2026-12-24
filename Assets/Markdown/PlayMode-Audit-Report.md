# 生存割草原型｜模拟运行与代码结构审查

**日期：2026 年 12 月 24 日**  
**对象：** 当前工作区内的 `StartScene`、`GamePlay`、玩法脚本、关联配置与预制体。  
**结果：** **14 项检查符合预期，复现 6 项问题。** 其中两项在当前默认配置和流程下就能出现，其余四项需要边界条件或测试注入。没有修改原工程的玩法代码、场景或配置。

## 测试是怎么做的

用团结引擎 `2022.3.62f3c1` 在**临时工程副本**中运行无界面 Play Mode。测试调用真实菜单、选角、奖励和死亡按钮的点击事件；经验球通过真实的 2D 触发器拾取；敌人使用项目的刷怪器、对象池和碰撞查询。为隔离各个问题，部分用例临时暂停普通刷怪、布置经验球或替换波次配置。测试结束后核对了原工程与副本中 13 个相关脚本、场景和资源文件，内容一致。

这不是人工完整试玩：**没有验证画面渲染、鼠标命中范围、键盘手感、WebGL 构建或长时间性能**。例如，敌人不可见的结论来自运行中 `SpriteRenderer.sprite` 实际为空且碰撞体启用，不是来自截图。

## 一、当前默认流程就会出现的问题

### 1. 高｜默认敌人的图片被清空，但它仍能碰撞

- **实测：** 从开始菜单选角进场，第一只默认敌人出生后，`SpriteRenderer` 已启用、碰撞体也已启用，但 `sprite == null`。同一个敌人预制体原本有图。
- **原因：** [Enemy.cs](../Scripts/Enemy/Enemy.cs) 20–27 行初始化时，只检查 `SpriteRenderer` 是否存在，随后无条件用 `config.image` 覆盖预制体的图。[默认波次](../Config/Enemy/GenerateWaveSO.asset) 引用的 [EnemyTest1.asset](../Config/Enemy/EnemyTest1.asset) 没有给 `image` 赋值，仍保留旧的 `perfab` 字段；[Enemy.prefab](../Art/Enemy/Enemy.prefab) 本身有有效的 `m_Sprite` 引用。
- **影响：** 玩家可能受到没有可见立绘的敌人碰撞和攻击，难以判断伤害来自哪里。这是最该先修的默认体验问题。
- **建议：** 给现有敌人资源补齐 `image`。如果允许敌人沿用预制体图片，就只在配置提供图片时覆盖；如果图片是必填项，就在进场前按敌人 ID 报出配置错误。加一条回归：从默认波次刷出的每种敌人都应有图。

### 2. 中｜第二次升级时，进度到 120 仍差一颗经验

- **实测：** 首次升级正常：20 颗 × 5 点 = 100 点，进入 2 级。之后再捡 24 颗，经验为 **`120`**，但门槛实际是 **`120.000008`**，没有弹奖励。第 25 颗才升到 3 级，留下 **`4.99999237`** 点经验。
- **原因：** [PlayerController.cs](../Scripts/Player/PlayerController.cs) 95–98 行用 `float` 计算 `100f × 1.2f` 并直接比较；[ExperienceCommand.cs](../Scripts/Player/Experoence/ExperienceCommand.cs) 35–37 行用同一浮点值扣除经验。
- **建议：** 如经验设计以整数点计，优先用整数保存经验和门槛，在计算下一等级时明确取整规则，让比较、扣除和 HUD 使用同一数值。若希望保留小数，则统一固定精度；不要只给比较加容差、扣除却仍用原值。回归固定验证“2 级门槛是 120，24 颗 5 点经验恰好升级”。

## 二、边界条件下复现的问题

| 优先级 | 如何复现、实际结果 | 结构原因与改进方向 |
| --- | --- | --- |
| **高（条件触发）** | **奖励面板被关闭后，游戏卡在暂停。** 在面板打开时，通过项目已有的 `UIKit.ClosePanel<RewardsPanel>()` 关闭，不触发选择。面板消失，但 `timeScale == 0`、`choosingReward == true`；审查脚本只有借用关闭前保存的回调才恢复。这不是当前正常按钮路径。 | [RewardsPanel.cs](../Scripts/UI/RewardsPanel.cs) 32–42 行只有“选中”会通知调用方，`OnClose` 不处理异常退出；[PlayerController.cs](../Scripts/Player/PlayerController.cs) 92–115 行把解除暂停绑定在选中回调。让单局流程统一持有暂停状态，并定义选中、取消、加载失败、切场景四种收尾。注意正常选择本来就是先关闭再回调，不能在 `OnClose` 里无条件恢复。 |
| **中** | **混合波次下第二种敌人一直刷不出来。** 测试波次排列为 `A、B`，场上上限设为 `1`，给 B 权重 `100`；击杀后留出名额，连续六次仍都是 A。上限本身没有突破。 | [EnemySpwn.cs](../Scripts/Enemy/EnemySpwn.cs) 35–47 行每次从列表头开始，满员即返回；[EnemySO.cs](../Scripts/Enemy/EnemySO.cs) 的 `weight` 不参与挑选。若期望按权重刷怪，就针对可用名额做权重抽样；若要保证每种都出，就按轮询或配额，不要仅靠列表顺序。默认波次只有一种怪，暂不影响该配置。 |
| **中** | **同层非玩家碰撞体会挡掉近战命中。** 在玩家身边放置一个深度更低、同属 `Player` 层的非玩家碰撞体：玩家血量保持 `100`；禁用该碰撞体，不改变攻击位置，再攻击则降为 `90`。 | [NormalAttack.cs](../Scripts/Enemy/EnemyAttack/NormalAttack.cs) 9–14 行只取 `OverlapBox` 给出的第一个碰撞体，若它没有玩家组件，就放弃整次攻击。可以限定专用受击层并校验其使用，或查询多个候选再找真正的玩家；若将来支持多碰撞体，还要按角色去重。 |
| **中** | **内部命令可以绕开升级条件。** 在 1 级、0 经验时直接发送一次 `LevelAdd(120f)`，得到 **2 级、−100 经验**。这是代码调用边界，不是普通玩家可操作的途径。 | [PlayerModel.cs](../Scripts/Player/PlayerModel.cs) 8–13 行公开可写等级、经验、门槛；[ExperienceCommand.cs](../Scripts/Player/Experoence/ExperienceCommand.cs) 31–38 行无条件升级。让 `TryLevelUp` 自己验证经验和正数门槛，再原子地更新经验、等级和下一级门槛。额外测试门槛为零、非法数值和未达标的情况。 |

## 三、通过了哪些正常场景

- **菜单 → 选角 → 战斗：** 选中的立绘、速度配置、初始装备和等级状态正确进入战斗场景。这里检查的是配置应用，不代表键盘手感已验证。
- **拾取 → 奖励 → 继续战斗：** 20 颗默认经验立即触发第一次升级；第二次也能正常给出 3 项奖励。重复调用旧奖励按钮没有重复增加装备。多级经验溢出能依次打开新面板，并在待选奖励处理完后恢复时间。
- **刷怪与对象池：** 暂停时刷怪时钟没有推进，场上上限为 1 时未超限。同一实例被击杀、重新出池后受 1 点伤害，血量为 `99`，初始速度为零。
- **攻击 → 死亡 → 重开：** 没有干扰物时，真实物理查询能命中玩家；血量归零只弹一个死亡面板。返回菜单并换角色后，状态重置为 1 级、0 经验和一把初始装备；新一局仍能升级，旧 HUD 没有中断回调。

## 四、代码结构：哪些应该保留，哪些值得重构

| 观察 | 优点 | 下一步 |
| --- | --- | --- |
| **武器配置、运行时和策略已分离** | [WeaponBase.cs](../Scripts/Equipment/Weapon/WeaponBase/WeaponBase.cs) 从配置生成独立的单局数据，攻击策略可以独立替换。装备目录不必随着玩家重开而重新构建。 | 继续保持配置只读，不把命中规则做成玩家控制器里的大分支。后续武器规则先从冷却、选目标和伤害三个独立维度拆。 |
| **奖励界面只展示候选和上报选择** | [EquipmentSystem.cs](../Scripts/Equipment/System/EquipmentSystem.cs) 负责候选资格与抽取，[RewardSingle.cs](../Scripts/UI/RewardSingle.cs) 只绑定按钮；测试也确认多级奖励能够接续。 | 把“交易完成还是意外退出”做成明确结果，同时集中处置暂停。先补关闭路径，不必重做奖励界面。 |
| **回收有明确的复用钩子** | [EnemyPoolSystems.cs](../Scripts/Enemy/EnemyPoolSystems.cs) 调用 `PrepareForSpawn`，它是重置血量、速度、冷却以及未来状态效果的好位置。 | 区分资源有效性、实例初始化和每次出生；在资源绑定阶段校验必需图片。对象池不应靠碰巧有预制体默认值掩盖资源迁移问题。 |
| **玩家控制器承担了过多职责** | 目前单文件能追踪移动、受伤、拾取到奖励，作为原型容易读。 | [PlayerController.cs](../Scripts/Player/PlayerController.cs) 同时管输入、受伤、经验、暂停和弹层，跨模块出错容易留下半完成状态。把“经验计算”放到可独立测试的规则模块，把“战斗／奖励／结束”交给单局流程；保留控制器的输入、表现与碰撞接入。 |
| **公开状态和配置缺少防线** | ScriptableObject 让敌人、角色和武器数据容易在 Inspector 调整。 | 给核心模型用只读属性和有校验的更新入口；在资源校验中检查必需引用、敌人 ID 唯一性、波次顺序和数值范围。默认敌人缺图、权重未消费，都是“编辑器可填”和“运行逻辑真正使用”未对齐的例子。 |

**未实测、但建议下一轮验证：** [PlayerController.cs](../Scripts/Player/PlayerController.cs) 在下令打开面板之前就暂停，面板加载失败没有兜底；本次实测的是「面板已打开、随后未选择就关闭」，不是打包资源缺失。[WebGL.cs](../Scripts/Core/WebGL.cs) 的资源启动路径与浏览器打包行为也未在本次验证范围内。

## 五、建议修复顺序与验收

1. **先修默认就能看到的缺图和经验门槛。** 默认波次第一只敌人有正确图片；首级仍是 20 颗，下一档 120 点时是 24 颗。
2. **统一单局暂停与升级入口。** 奖励意外关闭、加载失败和切换场景都不会留下无法恢复的暂停；未达标调用不能修改等级或经验；正常多级奖励仍顺序出现。
3. **扩展敌种前明确刷怪与命中规则。** 在只有一个空位的测试里，混合波次分布符合设计；碰撞查询不会被不相关碰撞体挡掉；同步验证敌种资源引用和唯一 ID。
4. **把这次最关键的用例固化。** 先保留两条默认流程回归（敌人有图、24 颗升下一级），再加奖励关闭、混合波次与死亡重开的 Play Mode 回归。

### 审查记录摘要

```text
PASS first_reward_at_20 — level=2, xp=0, pause=0
REPRO default_enemy_invisible — live sprite=null, collider enabled
REPRO float_threshold_24_vs_25 — xp=120, threshold=120.000008
PASS second_reward_and_overflow — xp=4.99999237 after 25th pickup
PASS pool_reuses_full_health — same instance, health=99 after one damage
REPRO mixed_wave_starves_second_enemy — A,A,A,A,A,A; B weight=100
REPRO non_player_masks_real_target — HP=100 with decoy, 90 without
PASS restart_resets_state — level=1, health=100, one starter weapon
REPRO reward_close_strands_pause — no panel, still paused
REPRO unguarded_direct_level_command — level=2, XP=-100
SUMMARY pass=14 (includes one audit-only recovery assertion), reproduced=6, failed=0
```

`failed=0` 表示审查断言没有意外失败，不代表游戏没有缺陷：上面 6 条 `REPRO` 是成功复现的问题。
