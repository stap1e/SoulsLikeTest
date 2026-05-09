# SoulsLike - Unity Souls-like Game Framework

Unity 2022.3 third-person Souls-like game framework with complete C# scripts.
Open `MyProject` in Unity Hub to start.

## Development Entry

- Main Unity project: `MyProject`
- Main script directory: `MyProject/Assets/Scripts`
- Legacy reference only: `Assets/Scripts`

`Assets/Scripts` is a historical leftover directory and is now treated as read-only reference.
All new requirements, reviews, searches, and code changes must target `MyProject/Assets/Scripts` only.

See `Docs/EngineeringConvergencePlan.md` for the low-risk convergence strategy, directory rules, and transition guidance.
See `Docs/DevelopmentGuidelines.md` for the executable development directory and layering rules.
See `CONTRIBUTING.md` for the day-to-day collaboration rules.

## Features Implemented

| System | Scripts | Feature |
|--------|---------|---------|
| Core | HealthSystem, StaminaSystem, IDamageable | HP/Stamina/Damage Interface |
| Movement | PlayerLocomotion, PlayerInput | Walk/Run/LockOn Movement/Gravity |
| Camera | CameraController | Free orbit + Lock-on follow + Collision |
| Lock-on | LockOnTarget | Lock/Unlock/Switch targets (Q/R) |
| Combat | PlayerCombat | Light/Heavy attack(3-combo)/Block/Dodge(i-frames) |
| Stats | PlayerStats | HP+Stamina/Death/Revive |
| Enemy AI | EnemyAI | Idle->Patrol->Chase->Attack state machine |
| Enemy | EnemyCombat, EnemyStats | Attack hitbox/Stagger/Death |
| Bonfire | Bonfire | Rest/Checkpoint/Reset enemies |
| Respawn | CheckpointManager | Record bonfire/Teleport on death (3s delay) |
| UI | UIManager, StatBarUI | HP/Stamina bars(smooth+preview)/Lock indicator/Death screen |
| Global | GameManager | Game state/Pause(ESC) |

## Quick Scene Setup

1. Open this folder in Unity Hub
2. Create Ground: Plane, Scale(20,1,20), Layer "Ground"
3. Player: Empty GO + CharacterController(Height:1.8,Radius:0.3) + all Player scripts + Animator. Tag="Player"
4. Camera: MainCamera GO + CameraController. Assign followTarget to Player
5. Enemy: Empty GO + CharacterController + Enemy scripts. Add patrol points to EnemyAI
6. Bonfire: Empty GO + SphereCollider(trigger) + Bonfire script
7. Global: GameManager GO + GameManager + CheckpointManager. Canvas + UIManager + child bars
8. Animator params: LightAttack, HeavyAttack, ComboIndex, Dodge, Block, Hit, Stagger, IsDead, Speed

## Controls

| Key | Action |
|-----|--------|
| WASD | Move |
| Mouse | Look |
| LMB | Light Attack (combo window) |
| Shift+LMB | Heavy Attack |
| RMB hold | Block |
| Space (moving) | Dodge |
| MMB | Lock-on/Unlock |
| Q/R | Switch lock target |
| E (near bonfire) | Rest |
| Shift | Run |
| ESC | Pause |
