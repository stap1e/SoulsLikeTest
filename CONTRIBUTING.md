# 协作约定

## 开发入口

- Unity 工程入口固定为 `MyProject`
- 主脚本目录固定为 `MyProject/Assets/Scripts`
- 根目录 `Assets/Scripts` 为历史残留，只读参考，不再继续更新

## 日常工作规则

- 新需求、改动说明、代码评审统一引用 `MyProject/Assets/Scripts`
- 搜索、排查、重构前，先确认操作范围在 `MyProject/Assets/Scripts`
- 如果发现改动落在 `Assets/Scripts`，默认按误修改处理
- 不从 `Assets/Scripts` 直接拷贝脚本回主目录，除非先完成差异审查

## 目录约定

- 运行时代码放在 `MyProject/Assets/Scripts`
- 静态配置优先放在 `MyProject/Assets/Data`
- 预制体建议放在 `MyProject/Assets/Prefabs`
- 场景建议放在 `MyProject/Assets/Scenes`

## 新增代码约定

- 新增脚本按职责放入 `Core`、`Player`、`Enemy`、`World`、`UI`
- 静态数据优先使用 ScriptableObject
- 运行时状态使用普通 C# 类或 MonoBehaviour
- 避免一次引入过多新系统，优先做当前阶段最小可行改动

## 变更前检查

- 是否只在 `MyProject/Assets/Scripts` 下修改
- 是否会影响移动、锁定、轻重攻击、闪避、格挡、敌人 AI、Bonfire、Checkpoint、BossEncounterTrigger
- 是否需要补充 Inspector 挂载说明和手动验证步骤

详细收敛说明见 `Docs/EngineeringConvergencePlan.md`。
开发目录与分层规范见 `Docs/DevelopmentGuidelines.md`。
