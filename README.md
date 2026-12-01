# Unity FPS Shooter

Простой 3D-шутер от первого лица на Unity: волны врагов, стрельба рейкастом, HP, очки, перезарядка.

## Требования

- Unity **2021.3 LTS** или новее (рекомендуется 2022.3 LTS)
- Модуль **AI Navigation** (NavMesh) — в 2022+ ставится через Package Manager (`Window > Package Manager > AI Navigation`)

## Сборка сцены с нуля (5 минут)

1. Создайте новый проект **3D (Built-in Render Pipeline)**.

2. **Арена**
   - `GameObject > 3D Object > Plane` — назовите `Ground`, Scale = (3, 1, 3).
   - Добавьте несколько кубов как укрытия, включите у них `Static`.

3. **NavMesh (чтобы враги ходили)**
   - `Window > AI > Navigation` → вкладка **Bake** → кнопка **Bake**.

4. **Игрок** — пустой объект `Player`:
   - Добавьте `Character Controller` (Height 2, Radius 0.5, Center Y = 1).
   - Tag = **Player**.
   - Дочерний куб `Body` (Scale 1×2×1, Position Y = 1) — это «тело».
   - Перетащите `Main Camera` внутрь `Player`, Position = (0, 1.6, 0), удалите у камеры Audio Listener если дублируется.
   - Повесьте скрипты: `MouseLook` (на камеру, в `Player Body` перетащите объект `Player`), `PlayerController`, `PlayerHealth`.

5. **Оружие**
   - Дочерний объект камеры `Gun` (куб, Scale 0.1×0.1×0.5, Position ~(0.3, -0.25, 0.5)).
   - Дочерний у `Gun` — пустой `Muzzle` на конце ствола + `Particle System` (маленький эффект) — перетащите в поле `Muzzle Flash`.
   - Скрипт `PlayerShooting` повесьте на `Player` (или камеру), перетащите `Main Camera` в `FPS Camera`, партикл — в `Muzzle Flash`.
   - `Impact Effect`: создайте Particle System, сделайте префаб, перетащите в поле `Impact Effect` (или оставьте пустым).

6. **Враг — префаб**
   - Куб (Scale 1×2×1), добавьте:
     - `Nav Mesh Agent` (Speed 3.5, Stopping Distance 1.5)
     - `Rigidbody` → **Kinematic = ON** (обязательно для триггеров)
     - `Capsule Collider` → **Is Trigger = ON** (для урона игроку)
     - Скрипты: `EnemyAI`, `EnemyHealth`, `EnemyDamage`
   - Сохраните как префаб `Assets/Prefabs/Enemy.prefab`.

7. **Менеджеры** — пустой объект `_Managers` со скриптами:
   - `GameManager`
   - `EnemyPool`
   - `WaveSpawner`: перетащите префаб врага в `Enemy Prefab`, объект `Player` — в `Player`.

8. **HUD**
   - `GameObject > UI > Canvas` (+ Event System создастся сам).
   - Внутри создайте 5 текстов (Legacy Text: `GameObject > UI > Text`): `HealthText`, `ScoreText`, `AmmoText`, `WaveText`, `GameOverText` (последний — по центру, крупный, пустой).
   - Пустой объект `_HUD` со скриптом `HUD`, перетащите тексты в соответствующие поля.

## Управление

| Клавиша | Действие |
|---|---|
| WASD | Движение |
| Мышь | Обзор |
| ЛКМ (зажать) | Огонь |
| R | Перезарядка / рестарт после Game Over |
| Space | Прыжок |

## Механики

- Волны: 5 врагов + 2 за каждую волну, HP врагов растёт на 15 за волну.
- +10 очков за убийство.
- Враг наносит 10 урона раз в секунду в контакте.
- Перезарядка 1.5 c при пустом магазине или по R.

## Идеи для развития

- Спринт (Shift) и покачивание камеры при ходьбе.
- Несколько видов оружия с переключением колесиком.
- Звуки: `AudioSource` на выстрел/попадание/урон.
- Аптечки и подбор патронов.
- Анимации врагов (mixamo.com — бесплатные персонажи и анимации).
