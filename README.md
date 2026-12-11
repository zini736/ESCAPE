# ESCAPE

Unity 2D 动作游戏（开发中）。

- 引擎：Unity 2022.3.62f3c1（中国版）
- 渲染管线：URP 2D
- 场景：`Assets/Scenes/Level01_Apartment.unity`（公寓关）

## 玩法

- `A / D` 左右移动，`Space` 跳跃
- 鼠标左键：近战挥刀，命中判据是以攻击点为圆心的圆形范围
- 敌人沿固定路线巡逻，进入侦测范围后停下瞄准并朝主角射击
- 敌人 1 点血，吃到一次攻击即消失

## 脚本

| 文件 | 作用 |
| --- | --- |
| `PlayerController.cs` | 主角移动、跳跃、落地检测 |
| `PlayerAttack.cs` | 挥刀攻击、冷却、左右朝向 |
| `CameraFollow.cs` | 摄像机横向平滑跟随 |
| `EnemyPatrol.cs` | 敌人来回巡逻与边界转身 |
| `EnemyDetection.cs` | 侦测主角、瞄准、发射子弹 |
| `EnemyBullet.cs` | 子弹飞行、命中判定、生命周期 |
| `EnemyHealth.cs` | 敌人血量与死亡 |

## 打开工程

1. Unity Hub → 打开 → 选中本目录
2. 打开 `Assets/Scenes/Level01_Apartment.unity`
3. 按 Play 运行

## 说明

- 本项目使用 Unity 中国版的 UOS 加密启动器模板，`Assets/UOSLauncherEncrypt/` 是模板自带的。
- `Library/`、`Temp/`、`Logs/`、`UserSettings/` 等生成目录已在 `.gitignore` 中排除，克隆后第一次打开 Unity 会重新导入素材。