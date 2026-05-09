# 敌人生成点 / 出生配置系统 场景搭建清单

按下面顺序在 Unity 场景里搭建即可。

| 步骤 | 对象名 | 组件 | 参数 | 作用 |
| --- | --- | --- | --- | --- |
| 1 | `EnemySpawnProfile_<敌人名>` | `EnemySpawnProfile`（ScriptableObject 资源） | `Enemy Prefab`=`敌人预制体` | 把一类敌人的默认出生规则做成可复用配置资产。 |
| 2 | `EnemySpawnProfile_<敌人名>` | `EnemySpawnProfile` | `Start Mode`=`SpawnOnStart` 或 `ManualOnly` | 决定进入场景时是否自动生成。普通小怪建议 `SpawnOnStart`。 |
| 3 | `EnemySpawnProfile_<敌人名>` | `EnemySpawnProfile` | `Rest Reset Mode`=`RespawnIfDead` 或 `ResetOrRespawn` | 决定玩家在篝火休息后，敌人是仅死亡后重生，还是活着也回出生点重置。普通小怪建议 `RespawnIfDead`。 |
| 4 | `EnemySpawnProfile_<敌人名>` | `EnemySpawnProfile` | `Parent Spawned Enemy To Point`=`On/Off` | 是否把生成出的敌人挂到生成点对象下，方便层级整理。 |
| 5 | `EnemySpawnProfile_<敌人名>` | `EnemySpawnProfile` | `Destroy Previous Enemy On Spawn`=`On` | 防止重复刷出多个同配置敌人。常规保持开启。 |
| 6 | `EnemySpawnProfile_<敌人名>` | `EnemySpawnProfile` | `Auto Collect Patrol Points From Children`=`On/Off` | 开启后会自动收集生成点子物体上的 `EnemyPatrolPoint`。 |
| 7 | `EnemySpawnProfile_<敌人名>` | `EnemySpawnProfile` | `Initial Spawn Delay`=`0~3` | 首次生成延迟。伏击、开门后刷怪可适当增加。 |
| 8 | `EnemySpawnProfile_<敌人名>` | `EnemySpawnProfile` | `Local Position Offset` / `Local Euler Offset` | 调整敌人相对生成点的出生位置和朝向。 |
| 9 | `EnemySpawnGroup_<区域名>` | `EnemySpawnGroup` | `Auto Collect Child Spawn Points`=`On` | 作为一个区域的刷怪根节点，统一收集子级生成点。 |
| 10 | `EnemySpawnGroup_<区域名>` | `EnemySpawnGroup` | `Spawn All On Start`=`Off` | 避免和生成点自己的 `Start Mode` 重复触发；一般关闭。 |
| 11 | `SpawnPoint_<敌人名>_01` | `EnemySpawnPoint` | `Profile`=`EnemySpawnProfile_<敌人名>` | 单个敌人的出生点，读取默认配置资产。 |
| 12 | `SpawnPoint_<敌人名>_01` | `EnemySpawnPoint` | `Use Profile Settings`=`On` | 直接继承配置资产参数；大多数生成点保持开启。 |
| 13 | `SpawnPoint_<敌人名>_01` | `EnemySpawnPoint` | `Enemy Prefab Override`=`空` 或 `特殊敌人预制体` | 只在这个点需要替换成特殊敌人时填写。 |
| 14 | `SpawnPoint_<敌人名>_01` | `EnemySpawnPoint` | `Auto Collect Patrol Points From Children`=`On` | 自动收集子节点巡逻点，无需手动拖数组。 |
| 15 | `SpawnPoint_<敌人名>_01` | `EnemySpawnPoint` | `Patrol Points`=`自动填充` 或 手动指定 | 给 `EnemyAI` 提供巡逻路线。没有巡逻需求可留空。 |
| 16 | `SpawnPoint_<敌人名>_01` | `EnemySpawnPoint` | `Start Mode Override` / `Rest Reset Mode Override` | 仅在 `Use Profile Settings` 关闭时使用，用于单点特殊规则。 |
| 17 | `SpawnPoint_<敌人名>_01` | `EnemySpawnPoint` | `Local Position Offset Override` / `Local Euler Offset Override` | 仅在 `Use Profile Settings` 关闭时生效，用于单点调整出生姿态。 |
| 18 | `Patrol_01` | `EnemyPatrolPoint` | `Order`=`0` | 巡逻点 1，数字越小越先到达。挂在对应 `SpawnPoint` 子物体下。 |
| 19 | `Patrol_02` | `EnemyPatrolPoint` | `Order`=`1` | 巡逻点 2，和上一个点形成巡逻路径。 |
| 20 | `Patrol_03` | `EnemyPatrolPoint` | `Order`=`2` | 巡逻点 3，可继续扩展。 |
| 21 | `Enemy_<敌人预制体>` | `EnemyStats` / `EnemyAI` / `EnemyCombat` / `CharacterController` / `Animator` | 确保敌人预制体已有这些组件 | 生成系统只负责刷出敌人，战斗与 AI 仍由敌人预制体自身组件驱动。 |
| 22 | `Bonfire_<区域名>` | `Bonfire` + Trigger Collider | `Is Lit`、`Rest Duration` | 玩家休息时会调用所有 `IResettableWorldObject`，让生成点按 `Rest Reset Mode` 重置。 |
| 23 | `SpawnTrigger_<区域名>` | `BoxCollider` | `Is Trigger`=`On` | 作为事件触发盒，玩家进入后触发刷怪。 |
| 24 | `SpawnTrigger_<区域名>` | `EnemySpawnTrigger` | `Spawn Groups`=`拖入 EnemySpawnGroup_<区域名>` | 进入触发盒后调用对应刷怪组的 `SpawnAll()`。 |
| 25 | `SpawnTrigger_<区域名>` | `EnemySpawnTrigger` | `Trigger Delay`=`0~3` | 控制触发后延迟多久开始刷怪。 |
| 26 | `SpawnTrigger_<区域名>` | `EnemySpawnTrigger` | `Trigger Once`=`On` | 常规埋伏怪建议只触发一次。 |
| 27 | `SpawnTrigger_<区域名>` | `EnemySpawnTrigger` | `Rearm On Rest`=`Off/On` | 若希望玩家篝火休息后该触发盒可再次触发，则开启。 |
| 28 | `SpawnTrigger_<区域名>` | `EnemySpawnTrigger` | `Objects To Enable / Disable` | 可联动开门、落闸、空气墙、提示特效等。 |
| 29 | `BossEncounter_<区域名>` | `BoxCollider` | `Is Trigger`=`On` | 作为 Boss 房入口触发盒。 |
| 30 | `BossEncounter_<区域名>` | `BossEncounterTrigger` | `Boss Spawn Point`=`Boss 的 EnemySpawnPoint` | 进入房间后生成 Boss，推荐 Boss 点配置为 `ManualOnly`。 |
| 31 | `BossEncounter_<区域名>` | `BossEncounterTrigger` | `Encounter Spawn Groups`=`小怪/机关组` | Boss 房触发时顺带刷护卫怪或机关怪。 |
| 32 | `BossEncounter_<区域名>` | `BossEncounterTrigger` | `Arena Blockers`=`雾门/空气墙/落闸` | 开战后封锁 Boss 房。 |
| 33 | `BossEncounter_<区域名>` | `BossEncounterTrigger` | `Victory Reward` / `Post Boss Bonfire` | Boss 死亡后显示奖励并启用战后篝火。 |
| 34 | `BossEncounter_<区域名>` | `BossEncounterTrigger` | `Objects To Enable On Start / Disable On Start` | 开战瞬间联动特效、UI、镜头或关门。 |
| 35 | `BossEncounter_<区域名>` | `BossEncounterTrigger` | `Objects To Enable On Victory / Disable On Victory` | 胜利后打开出口、播放奖励特效、关闭空气墙。 |
| 36 | `BossEncounter_<区域名>` | `BossEncounterTrigger` | `Trigger Once` / `Rearm On Rest` | 决定 Boss 房是否只能触发一次，以及篝火休息后是否重新布置。 |

## 推荐层级结构

```text
SampleScene
|- EnemySpawnGroup_Courtyard
|  |- SpawnPoint_Hollow_01
|  |  |- Patrol_01
|  |  |- Patrol_02
|  |- SpawnPoint_Hollow_02
|  |- SpawnPoint_Knight_01
|- SpawnTrigger_Courtyard
|- BossEncounter_Bridge
|  |- BossSpawnPoint_Guardian
|- Bonfire_Courtyard
```

## 常用搭建方案

| 场景需求 | 推荐配置 |
| --- | --- |
| 普通站桩小怪 | `Start Mode=SpawnOnStart`，`Rest Reset Mode=RespawnIfDead`，无巡逻点 |
| 巡逻敌人 | `Auto Collect Patrol Points From Children=On`，在生成点下放 2 个以上 `EnemyPatrolPoint` |
| 门后伏击怪 | `Start Mode=ManualOnly`，再放一个 `EnemySpawnTrigger`，由触发盒调用 `SpawnAll()` |
| 篝火休息后全部回位 | `Rest Reset Mode=ResetOrRespawn` |
| 单个生成点想刷不同敌人 | 在该点填写 `Enemy Prefab Override` |
| Boss 房一体化 | 使用 `BossEncounterTrigger`，统一处理开战、关门、刷 Boss、Boss 死亡奖励与战后篝火 |
