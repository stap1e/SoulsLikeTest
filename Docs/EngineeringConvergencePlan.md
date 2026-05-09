# 工程目录收敛方案

## 目标

- 统一 `MyProject/Assets/Scripts` 为唯一主开发目录。
- 将 `Assets/Scripts` 标记为历史残留，只读参考，不再继续更新。
- 在不删除高风险脚本、不大规模重构的前提下，先完成文档和流程收口。

## 当前结论

- 唯一完整 Unity 工程位于 `MyProject`。
- `MyProject/Assets/Scripts` 包含现行玩法主线和新增系统。
- `Assets/Scripts` 没有独有脚本，且部分同名脚本已和主目录实现产生功能分叉。
- 因此后续开发、评审、搜索、改动都必须只针对 `MyProject/Assets/Scripts`。

## 低风险收敛策略

### 阶段 A：立即执行

- 在仓库文档中明确 `MyProject` 是唯一 Unity 工程入口。
- 在仓库文档中明确 `MyProject/Assets/Scripts` 是唯一主脚本目录。
- 在仓库文档中明确 `Assets/Scripts` 是历史残留，只读参考，不再更新。
- 评审、排查、需求说明、任务拆分时，统一使用 `MyProject/Assets/Scripts` 作为路径基准。

### 阶段 B：过渡期约束

- 不立即删除 `Assets/Scripts`，避免误伤未知引用或外部使用习惯。
- 不从历史目录拷贝脚本回主目录，除非先做差异审查。
- 如果必须参考历史目录，只允许“查看”，不允许继续在那里提交新改动。
- 新增脚本一律放入 `MyProject/Assets/Scripts` 或其规范化子目录。

### 阶段 C：后续再决定

- 等文档、流程和团队习惯稳定后，再评估是否归档或移除 `Assets/Scripts`。
- 如果未来要做迁移或删除，先补齐 Unity `.meta` 风险确认，再做引用验证。

## 历史目录过渡策略

### `Assets/Scripts` 的定位

- 定位为历史残留目录。
- 用途仅限只读参考、差异追溯、旧方案对照。
- 不作为运行目录、开发入口或代码评审基线。

### 团队协作约束

- 新需求说明必须写明主目录为 `MyProject/Assets/Scripts`。
- Review 时如果发现改动落在 `Assets/Scripts`，默认视为误修改。
- 搜索问题时，优先限定在 `MyProject/Assets/Scripts` 范围内。
- 如果 IDE 工作区支持排除目录，建议把 `Assets/Scripts` 设为低优先级或排除搜索结果。

## 推荐目录约定

### 代码目录

- 主代码目录：`MyProject/Assets/Scripts`
- 推荐子目录保持按职责划分：
  - `Core`
  - `Player`
  - `Enemy`
  - `World`
  - `UI`

### 数据目录

- 推荐新增静态数据主目录：`MyProject/Assets/Data`
- ScriptableObject 按系统划分子目录：
  - `MyProject/Assets/Data/Enemy`
  - `MyProject/Assets/Data/Player`
  - `MyProject/Assets/Data/World`
  - `MyProject/Assets/Data/UI`

### 资源目录建议

- 预制体建议放在 `MyProject/Assets/Prefabs`
- 场景建议放在 `MyProject/Assets/Scenes`
- 美术和临时灰盒资源不要与 `Scripts`、`Data` 混放

## 命名约定

### C# 脚本

- 类名和文件名保持一致。
- 运行时行为脚本使用名词或名词短语，例如 `PlayerCombat`、`BossEncounterTrigger`。
- 接口统一使用 `I` 前缀，例如 `IResettableWorldObject`。
- 过渡兼容层需带明显语义，例如 `Legacy`、`Deprecated` 或包装器说明，避免误当主实现。

### ScriptableObject

- 资源命名建议使用 `类型_用途` 格式，例如 `EnemySpawnProfile_HollowSoldier`
- 只存静态配置，不存关卡运行态

### 场景对象

- 关键交互对象建议带职责前缀，例如：
  - `Bonfire_Courtyard`
  - `BossEncounter_Bridge`
  - `EnemySpawnGroup_Courtyard`
  - `SpawnPoint_Hollow_01`

## 依赖方向建议

- `Core` 可被所有系统依赖，但尽量不反向依赖具体玩法层。
- `Player` 依赖 `Core`，不依赖 `UI` 的具体实现细节。
- `Enemy` 依赖 `Core`，与 `World` 的关系尽量通过接口或配置连接。
- `World` 负责关卡对象编排、遭遇触发、重置和流程控制。
- `UI` 只消费运行时状态，不反向驱动核心战斗逻辑。
- 新增静态配置优先通过 ScriptableObject 注入，避免把可配置数据硬编码到 MonoBehaviour。

## 推荐修改清单

- 已完成：在 `README.md` 明确 Unity 工程入口和主脚本目录。
- 已完成：新增本规范文档，作为工程收敛和后续迭代基线。
- 建议后续执行：任务模板、评审说明、需求描述统一引用 `MyProject/Assets/Scripts`。
- 建议后续执行：IDE 或工作区搜索配置排除 `Assets/Scripts`。
- 建议后续执行：未来新增 ScriptableObject 资源统一落在 `MyProject/Assets/Data`。
- 建议后续执行：等确认 `.meta` 和引用风险后，再评估历史目录归档或移除。

## 风险说明

- 现在立即删除 `Assets/Scripts` 的风险高于收益，因为仍需确认是否存在未纳入版本库的 Unity 引用信息。
- 双目录继续并行更新会持续制造误修改风险，这也是当前最需要先收口的点。
- 已功能分叉的重复脚本如果被错误回拷，会直接影响篝火重置、刷怪、Boss 遭遇、输入判定等现有功能。
- 因此当前阶段最合理的动作是先定规则、先写文档、先统一入口，不先动大规模代码和文件迁移。

## 是否建议立即动手改代码

- 不建议立即做大规模代码迁移或目录删除。
- 建议立即执行的只有低风险动作：文档声明、流程统一、搜索范围收口、后续开发入口统一。
- 如果后续进入下一阶段，优先做“规范落地”类小改动，而不是结构性重构。
