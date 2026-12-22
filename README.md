# Game2D

基于 Unity 2022.3 开发的 2D 俯视角动作 Roguelike 游戏 Demo。玩家可使用近战与弓箭对抗敌人，通过击杀获取经验、升级技能树，并利用掉落物与商店系统强化角色。

## 功能特性

- **角色控制**：WASD 移动与八方向瞄准，近战攻击 / 防御 / 弓箭射击，攻击冷却与受击击退（协程实现）
- **敌人 AI**：`Idle / Chasing / Attacking / Knockback` 四态状态机，基于 `OverlapCircleAll` 的视野检测、攻击范围判定与动画切换
- **成长系统**：敌人死亡事件驱动经验获取与升级，技能树按前置条件解锁并分配技能点，玩家属性由单例 `StatsManager` 统一管理
- **物品与商店**：ScriptableObject 配置物品与技能数据，实现掉落拾取、背包格子与堆叠、金币买卖及商店 UI
- **地形表现**：Tilemap 高低差进出触发，动态切换碰撞体与角色 `sortingOrder` 实现遮挡层次

## 技术栈

- Unity 2022.3.62f3c1 / C#
- Rigidbody2D、Collider2D、Animator、Tilemap、UGUI + TextMeshPro
- ScriptableObject 数据驱动、C# 事件（`Action` / `delegate`）、协程、有限状态机

## 操作说明

| 按键 | 功能 |
| --- | --- |
| W / A / S / D | 移动与瞄准方向 |
| J | 近战攻击 / 弓箭射击（随武器形态切换） |
| K | 防御 |
| Space | 在生成点生成敌人（调试用） |

## 运行方式

1. 使用 Unity 2022.3.62f3c1 打开本项目
2. 打开场景 `Assets/Scenes/SampleScene.unity`
3. 点击 Play 运行

## 目录结构

- `Assets/Scripts/Player/`：移动、攻击、弓箭、生命值与状态 UI
- `Assets/Scripts/Enemy/`：敌人生成、移动状态机、攻击、血量、击退
- `Assets/Scripts/Shop/`、`Assets/Scripts/ShopAddon/`：物品 ScriptableObject、掉落、背包与商店
- `Assets/Scripts/skill/`：技能树、技能槽与技能配置
- `Assets/Scripts/Tilemap/`：高低差地形进出逻辑
- `Assets/Animations/`、`Assets/Prefabs/`、`Assets/Scenes/`：动画、预制体与场景

## 作者

[yqy241](https://github.com/yqy241)
