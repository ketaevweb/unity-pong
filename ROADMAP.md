# ROADMAP — план из 8 этапов

Работай сверху вниз. Не переходи к следующему этапу, пока не выполнен Definition of Done текущего.
Скрипты-заготовки лежат в `Assets/Scripts/` — в них стоят задачи `TODO(...)`. Редакторские шаги делаются руками в Unity.

> Нюанс Unity 6: если на вызовы `Input.GetKeyDown` / `Input.GetAxisRaw` появится ошибка `InvalidOperationException`,
> открой Edit → Project Settings → Player → Active Input Handling и поставь **Input Manager (Old)** или **Both**.

---

## Этап 0. Настройка проекта (1 вечер)

**Цель:** пустой открытый проект под контролем Git.

**В редакторе:**
1. Unity Hub → New Project → шаблон **Universal 2D**. Имя: `unity-pong` (или открой этот репозиторий через Add, если клонировал — тогда просто создай пустую сцену).
2. Сохрани сцену: `Assets/Scenes/Game.unity` (File → Save As).
3. Проверь Git: в папке проекта `git status` — папки `Library/`, `Temp/` не должны попадать в изменения (`.gitignore` уже настроен).
4. Сделай коммит после того, как Unity создаст `ProjectSettings/` и `Packages/`.

**Концепции:** интерфейс Unity (Hierarchy, Scene, Game, Inspector, Project, Console); разница Scene и Game; Play Mode.

**Definition of Done:** проект открывается, пустая сцена сохранена, `git log` показывает первый коммит.

**Коммит:** `chore: init unity project`

---

## Этап 1. Ракетка двигается (2–3 вечера)

**Цель:** ракетка игрока двигается вверх/вниз и не выходит за границы.

**В редакторе:**
1. Hierarchy → правый клик → 2D Object → Sprites → **Square**. Переименуй в `Paddle`.
2. В Inspector задай Scale: `(0.5, 3, 1)`.
3. Main Camera: Orthographic Size = 5 (высота поля = 10 юнитов).
4. Перетащи скрипт `PaddleController.cs` на объект `Paddle` (или Add Component).

**В коде (`PaddleController`):**
- TODO: читать ввод `Input.GetAxisRaw("Vertical")` в `Update()`.
- TODO: сдвигать `transform.position` по Y на `speed * Time.deltaTime`.
- TODO: ограничивать Y через `Mathf.Clamp(..., minY, maxY)`.

**Концепции:** класс и MonoBehaviour; жизненный цикл (Awake/Start/Update); `[SerializeField] private` vs `public`; Vector3; Time.deltaTime (почему без него скорость зависит от FPS); Mathf.Clamp.

**Definition of Done:** ракетка двигается на W/S и стрелках, у границ останавливается, скорость одинаковая при любом FPS.

**Коммит:** `feat: paddle movement with clamped bounds`

---

## Этап 2. Мяч и физика отскока (2–3 вечера)

**Цель:** мяч летит и упруго отскакивает от верхней и нижней стен.

**В редакторе:**
1. 2D Object → Sprites → **Circle** → переименовать `Ball`, Scale ~`(0.5, 0.5, 1)`.
2. Ball → Add Component → **Rigidbody2D**: Gravity Scale = 0, Collision Detection = Continuous, Freeze Rotation Z включён.
3. Project → правый клик → Create → 2D → **Physics Material 2D**, имя `Bounce`: Bounciness = 1, Friction = 0. Назначить его CircleCollider2D мяча (позже — и стенам, и ракеткам).
4. Стены: два объекта Square, Scale `(18, 0.5, 1)`, позиции `(0, 5.5)` и `(0, -5.5)`; на каждой BoxCollider2D (обычный, не триггер).
5. Скрипт `BallLauncher.cs` на Ball.

**В коде (`BallLauncher`):**
- TODO: `Launch()` — случайное направление (±45° влево/вправо через `Random.Range`), задать `rb.velocity = dir * startSpeed`.
- TODO: вызвать `Launch()` в `Start()`.

**Концепции:** Rigidbody2D (velocity, Gravity Scale); Physics Material 2D; Random.Range; нормализация направления; OnCollisionEnter2D.

**Definition of Done:** мяч стартует из центра, отскакивает от обеих стен, скорость не растёт и не падает.

**Коммит:** `feat: ball launch and wall bounces`

---

## Этап 3. ИИ-соперник (2 вечера)

**Цель:** вторая ракетка следит за мячом.

**В редакторе:**
1. Дублируй `Paddle` (Ctrl+D) → переименовать `PaddleAI`, позиция x ≈ 8.
2. Скрипт `AIController.cs` на `PaddleAI`; в поле `ball` инспектора перетащи объект `Ball`.

**В коде (`AIController`):**
- TODO: цель = `ball.position.y`.
- TODO: двигаться к цели, но не быстрее `speed * Time.deltaTime` за кадр (подсказка: `Mathf.MoveTowards`).
- TODO: мёртвая зона `deadZone`, чтобы ракетка не дрожала возле мяча.
- TODO: те же границы Y, что у игрока.

**Концепции:** методы и параметры; ссылки на другие объекты (`[SerializeField] Transform`); инкапсуляция; рефлексия: как убрать дублирование с `PaddleController` (общий компонент? наследование?) — взвесь плюсы и минусы, это и есть архитектурное мышление.

**Definition of Done:** ИИ догоняет мяч, но проигрывает в быстром розыгрыше; дрожания у мяча нет.

**Коммит:** `feat: simple AI opponent`

---

## Этап 4. Голы и счёт (2–3 вечера)

**Цель:** гол фиксируется, счёт на экране обновляется.

**В редакторе:**
1. Две «стены-гола»: Square, Scale `(0.5, 12, 1)`, позиции x ≈ −9.5 и 9.5; BoxCollider2D → **Is Trigger** включён. Переименовать `GoalLeft` / `GoalRight`.
2. Ball: в Inspector → Tag → Add Tag → `Ball`, назначить.
3. UI: Hierarchy → UI → **Text - TextMeshPro** (при первом использовании согласиться Import TMP Essentials) → два текста `ScorePlayer` и `ScoreAI` вверху экрана.
4. Скрипты `GoalZone.cs` и `ScoreManager.cs`: первый — на обе зоны (у `GoalRight` в инспекторе `scorerId = 2`, у `GoalLeft` оставить 1), второй — на пустой объект `_Managers`.

**В коде:**
- `GoalZone`: TODO: `OnTriggerEnter2D` → если вошёл объект с тегом `Ball` → `OnGoalScored?.Invoke(scorerId)`.
- `ScoreManager`: TODO: подписаться на событие в `OnEnable`, отписаться в `OnDisable` (парой!); в обработчике увеличить счёт нужной стороны и обновить TMP-тексты.

**Концепции:** триггеры vs обычные коллайдеры; события и делегаты (`Action<T>`, `?.Invoke`); правило «каждая подписка имеет отписку»; слабая связанность — зона не знает про UI.

**Definition of Done:** мяч улетает за ракетку — счёт соответствующей стороны растёт, текст на экране обновляется.

**Коммит:** `feat: goal detection and score UI`

---

## Этап 5. Игровой цикл (3–4 вечера)

**Цель:** подача → игра → гол → победа → рестарт.

**В редакторе:**
1. UI → Image на весь экран (тёмный полупрозрачный), поверх — Text `GameOverText` («Game Over. Press R»). Сгруппировать под панелью `GameOverPanel`, в инспекторе снять галочку Active.
2. Скрипт `GameManager.cs` на `_Managers`; в поля перетащить Ball, ScoreManager, GameOverPanel.

**В коде (`GameManager`):**
- TODO: `enum GameState { Serve, Playing, GameOver }` и свойство `State` с приватным сеттером.
- TODO: по голу — пауза мяча и повторная подача через **корутину** (задержка 1–2 сек).
- TODO: при достижении 11 очков — Game Over: панель активна, мяч остановлен.
- TODO: рестарт по R/Space: `SceneManager.LoadScene(...)`.
- Реализуй `ResetAndLaunch()` в `BallLauncher`: мяч в центр, velocity = 0, снова `Launch()`.

**Концепции:** enum и switch; корутины (`IEnumerator`, `yield return`, `WaitForSeconds`); SceneManager; паттерн «машина состояний» — основа поведения в любых играх.

**Definition of Done:** полный цикл — подача, игра, гол, победа при 11 очках, рестарт.

**Коммит:** `feat: game state machine with serve and win`

---

## Этап 6. Звук и «сочность» (2 вечера)

**Цель:** игра звучит и выглядит живой.

**В редакторе:**
1. Скачать бесплатные звуки (kenney.nl — наборы «Interface Sounds», «Casino Audio»): отскок, гол, победа.
2. Создать скрипт `SoundPlayer.cs` самостоятельно: статический метод `PlayClip(AudioClip clip, Vector3 pos)` → `AudioSource.PlayClipAtPoint(...)`.
3. Вызывать при отскоке (`OnCollisionEnter2D` в `BallLauncher`) и при голе.
4. Particle System «взрыв» при голе → сохранить как префаб → спавнить через `Instantiate`.

**Концепции:** AudioSource; Instantiate/Destroy; префабы; статические хелперы.

**Definition of Done:** отскоки и голы со звуком, при голе — эффект частиц.

**Коммит:** `feat: sounds and goal effects`

---

## Этап 7. Меню, пауза, сборка (2–3 вечера)

**Цель:** проект превращается в продукт, который можно дать другу.

**В редакторе:**
1. Новая сцена `Menu`: кнопки Start, Exit (UI → Button - TextMeshPro). Скрипт `MainMenu.cs` — самому, по аналогии с пройденным.
2. В игровой сцене: пауза по Esc (`Time.timeScale = 0/1`), кнопка «В меню».
3. File → Build Profiles → добавить обе сцены → собрать **Windows Build** (или Android APK).

**Концепции:** несколько сцен, Build Profiles, Time.timeScale, UI-события кнопок.

**Definition of Done:** билд запускается; меню → игра → пауза → рестарт работают без редактора.

**Коммит:** `feat: main menu, pause and build`

**Портфолио-финал:** запиши GIF геймплея (ScreenToGif/OBS), добавь в README секцию «Скриншоты», залей билд на itch.io. Это первый проект в портфолио, на который можно давать ссылки работодателям.

---

## Этап 8. Идеи прокачки (по желанию, в ветке `features`)

- Сложность: ИИ ускоряется по мере роста счёта.
- Режим 2 игроков (W/S и ↑/↓).
- PlayerPrefs: сохранение результата → потом сериализация в JSON.
- Мобильное управление (Input System, тач-зоны).
- Первый тест: Unity Test Framework на логику счёта.

---

## Что после Pong (дорожная карта пет-проектов)

1. **Arkanoid** — списки, уровни, разрушение блоков, спавн.
2. **Flappy Bird** — состояния игры, спавн препятствий, пулинг объектов.
3. **Mini Tower Defense** — вейпоинты, башни, снаряды, волны врагов.
4. **Merge-механика** — сетка, инвентарь, drag-and-drop, сохранения (шаг в сторону гачи из «вакансии мечты»).
