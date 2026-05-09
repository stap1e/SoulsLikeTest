# 开发规范文档

## 适用范围

- 本规范适用于当前仓库后续的功能开发、代码评审、问题排查和目录扩展。
- 本规范只约束开发入口、目录分层和新增系统放置方式，不要求为规范目的改动现有玩法逻辑。

## 主代码目录

- 唯一主代码目录：`MyProject/Assets/Scripts`
- 后续需求、评审、搜索、改动全部只针对 `MyProject/Assets/Scripts`

## 历史目录

- 禁止直接开发的历史目录：`Assets/Scripts`
- 该目录仅用于只读参考、差异追溯和旧实现对照
- 不在该目录新增、修改或回拷脚本

## 代码与数据分层

- 运行时代码放在 `MyProject/Assets/Scripts`
- 配置数据放在 `MyProject/Assets/Data`
- 可序列化静态配置优先使用 ScriptableObject
- 运行时状态、流程状态、临时缓存不写入 ScriptableObject

## Inspector 配置类与运行时状态类分工

- Inspector 配置类：
  - 负责可调参数、静态配置、资源引用、默认规则
  - 优先使用 ScriptableObject 或 `MonoBehaviour` 的序列化字段承载
  - 目标是便于策划和关卡搭建在 Inspector 中配置
- 运行时状态类：
  - 负责生命值、冷却、临时 Buff、战斗状态、流程状态等运行态数据
  - 使用普通 C# 类或 `MonoBehaviour` 维护
  - 不把运行时变化直接回写到静态配置资产

## 最小目录规范

- 当前已有系统继续保留在现有目录：
  - `Core`
  - `Player`
  - `Enemy`
  - `World`
  - `UI`
- 未来新增系统建议在 `MyProject/Assets/Scripts` 下按职责建目录：
  - `Combat`
  - `Progression`
  - `Items`
  - `SaveSystem`
  - `NPC`
- 对应的静态配置建议在 `MyProject/Assets/Data` 下建立同名目录：
  - `Combat`
  - `Progression`
  - `Items`
  - `SaveSystem`
  - `NPC`

## 新系统放置建议

- `Combat`
  - 放通用战斗规则、伤害结算、命中定义、可复用战斗配置
  - 现有 `Player`、`Enemy` 中已稳定运行的战斗脚本先不为了目录规范迁移
- `Progression`
  - 放等级成长、属性成长、升级规则、解锁条件
- `Items`
  - 放物品定义、背包数据、掉落表、装备配置
- `SaveSystem`
  - 放存档接口、序列化结构、存档读写流程
- `NPC`
  - 放 NPC 交互、对话、商店、任务入口

## 依赖方向

- `Core` 为基础层，尽量不反向依赖具体玩法系统
- 具体玩法系统优先依赖 `Core`
- `UI` 读取运行时状态，不直接承载核心规则
- `World` 负责关卡编排、触发器和场景流程
- 新系统之间优先通过接口、配置或清晰的数据边界协作，避免双向硬耦合

## 执行规则

- 新增脚本前先确认目录归属，不以“先随便放一个目录”为默认做法
- 如无明确理由，不修改 `Assets/Scripts`
- 如需新增配置资产，优先在 `MyProject/Assets/Data` 下落位
- 如目录规划与现有架构冲突，先记录冲突点，再决定是否迁移

## 当前阶段约束

- 本规范落地阶段不顺手调整现有战斗或敌人逻辑
- 本规范用于降低后续迭代成本，不作为立即重构现有代码的理由

相关文档：

- `Docs/EngineeringConvergencePlan.md`
- `CONTRIBUTING.md`
