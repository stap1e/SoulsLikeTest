# Bonfire UI Setup Checklist

## 适用范围

- 本清单用于在 Unity 场景中快速落地最小 `Bonfire` 升级原型 UI。
- 适用于当前仓库的 `BonfireMenuUI`、`UIManager`、`SaveService`、`PlayerProgressionController` 组合。
- 目标是快速搭出可验证闭环，不追求最终美术表现。

## 前置条件

- 已打开 `MyProject`
- 当前场景中存在玩家对象
- 玩家对象已挂：
  - `PlayerInput`
  - `PlayerStats`
  - `PlayerProgressionController`
- 场景中存在：
  - `Bonfire`
  - `CheckpointManager`
  - `SaveService`
- 如果要验证存档恢复，相关世界对象已挂 `PersistentId`

## Builder 使用流程

### 一键生成

- 打开目标场景
- 在 Unity 顶部菜单执行 `SoulsLike/Builder/Setup Bonfire Menu UI`
- Builder 会自动查找或创建：
  - `Canvas`
  - `EventSystem`
  - `UIManager`
  - `InteractPrompt`
  - `BonfireMenuPanel`

### 自动绑定内容

- `UIManager.interactPrompt`
- `UIManager.bonfireMenu`
- `BonfireMenuUI.root`
- `BonfireMenuUI` 的文本引用
- `BonfireMenuUI` 的按钮引用

## 场景检查项

### 玩家侧

- 玩家对象有 `CharacterController`
- 玩家对象有 `PlayerInput`
- 玩家对象有 `PlayerStats`
- 玩家对象有 `PlayerProgressionController`
- `PlayerProgressionController` 已绑定 `PlayerProgressionConfig`

### 存档侧

- 场景中存在 `SaveService`
- `SaveService` 可选绑定 `SaveSystemConfig`
- 需要持久化的 `Bonfire` 已挂 `PersistentId`
- 如需验证 Boss/Shortcut 持久化，对应对象也已挂 `PersistentId`

### UI 侧

- 场景中存在 `Canvas`
- 场景中存在 `EventSystem`
- 场景中存在 `UIManager`
- `UIManager` 已绑定 `BonfireMenuUI`
- `BonfireMenuPanel` 初始状态为隐藏

## Bonfire 菜单包含内容

- 当前等级
- 当前货币
- 升级花费
- 未分配属性点
- 四项属性：
  - `Vigor`
  - `Endurance`
  - `Strength`
  - `Dexterity`
- 操作按钮：
  - `Level Up`
  - `+ Vigor`
  - `+ Endurance`
  - `+ Strength`
  - `+ Dexterity`
  - `Close`

## 运行时预期行为

- 玩家靠近 `Bonfire` 按 `E`
- 休息完成后自动打开 Bonfire 菜单
- 菜单打开时：
  - 玩家输入被阻断
  - 鼠标显示并解锁
- 菜单关闭时：
  - 玩家输入恢复
  - 鼠标隐藏并重新锁定
- 升级或加点成功后立即刷新面板
- 升级或加点成功后立即触发保存

## 最小手动验证流程

1. 进入场景并确认 `SaveService`、玩家、`Bonfire` 都已存在。
2. 执行 `SoulsLike/Builder/Setup Bonfire Menu UI`。
3. 进入 Play Mode。
4. 靠近 `Bonfire` 按 `E`。
5. 确认休息完成后自动弹出 Bonfire 菜单。
6. 确认面板显示等级、货币、升级花费和四项属性。
7. 点击 `Level Up`，确认等级提升且货币减少。
8. 点击任一属性按钮，确认未分配点数减少且属性增加。
9. 若提升 `Vigor`，确认生命上限变化；若提升 `Endurance`，确认体力上限变化。
10. 关闭菜单，确认角色输入恢复。
11. 再次进入场景或重新读档，确认升级结果仍被保留。

## 常见问题排查

- 面板不显示：
  - 检查 `UIManager.bonfireMenu` 是否已绑定
  - 检查 `Bonfire` 休息流程是否正常执行完成
- 按钮无效：
  - 检查 `PlayerProgressionController` 是否存在
  - 检查是否有足够货币或未分配属性点
- 关闭后角色仍无法移动：
  - 检查 `UIManager.CloseBonfireMenu()` 是否被调用
  - 检查 `PlayerInput.InputBlocked` 是否恢复为 `false`
- 升级结果未保存：
  - 检查场景中是否存在 `SaveService`
  - 检查 `SaveService` 是否成功初始化单存档

## 当前阶段边界

- 不包含最终美术 UI
- 不包含复杂手柄/键盘导航
- 不包含装备、背包、任务、NPC 界面
- 仅用于验证 `Bonfire -> 升级 -> 数值生效 -> 存档保存` 闭环
