# 配置数据目录说明

此目录 `MyProject/Assets/Data` 用于放置可序列化的静态配置数据。

## 放置原则

- 优先放 ScriptableObject 资源
- 放 Inspector 需要直接配置和复用的静态数据
- 不放运行时临时状态

## 推荐子目录

- `Enemy`
- `Player`
- `World`
- `UI`
- `Combat`
- `Progression`
- `Items`
- `SaveSystem`
- `NPC`

## 不建议放入此目录的内容

- 场景运行时状态
- 临时缓存
- 纯代码脚本
- 需要在运行时频繁变化并回写的对象

如无特殊原因，新增配置资产优先落在此目录及其子目录下。
