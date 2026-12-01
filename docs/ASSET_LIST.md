# Asset List & лицензии

27.11.2026. Список для локального импорта. Архивы и распакованные исходники хранятся в `_SourceAssets/` в корне проекта. Этот каталог находится за пределами импорта Unity и исключён из Git. Названия файлов проверены по загруженным архивам (ZIP/7z). Источники — ранее подобранные страницы. Сведения без приложенного файла лицензии требуют сохранения подтверждения с сайта до сдачи. Лицензия на готовую игру не равна разрешению распространять исходные ассеты.

## 1. Источники
| Asset | Локальный файл | Источник | Лицензия / статус |
|---|---|---|---|
| CraftPix Free Idle Turret Defense Asset Kit | craftpix-net-206389-free-idle-turret-defense-asset-kit.zip | https://craftpix.net/freebies/free-idle-turret-defense-asset-kit/ | Собственная; license.txt содержит ссылку https://craftpix.net/file-licenses/; **блокер открытой передачи исходников** |
| Colored Spheres | coloredspheres.7z | https://opengameart.org/content/colored-spheres | CC0 по предыдущему подбору; в архиве нет лицензии, сохранить страницу |
| Glow Circle | glowCircle.png | https://opengameart.org/content/glow-circle | CC0 по предыдущему подбору; сохранить страницу |
| Animated Orb — Joseph Crown | Animated Orb.zip | https://opengameart.org/content/powerup-animated-orb | README: attribution free, commercial/noncommercial; CC0 по предыдущему подбору, сохранить страницу |
| Kenney Particle Pack 1.1 | kenney_particle-pack.zip | https://kenney.nl/assets/particle-pack | CC0 подтверждена License.txt |
| Bomb SVG | bomb.svg | предположительно https://opengameart.org/content/2d-bomb или https://opengameart.org/content/bomb-sprite-vector-image | Точная страница не установлена по файлу; резерв, не использовать/не включать до проверки |
| Wenrexa Minimalism SciFi | wenrexaassetsui_scifi.zip | https://opengameart.org/content/assets-ui-minimalism-scifi | CC0 по предыдущему подбору, в архиве нет лицензии, сохранить страницу |
| Late Night UI Kit v1.0 — Lazy Neon Studio | lazyneon-late-night-ui-kit-vol1-v1.0.zip | https://lazyneonstudio.itch.io/late-night-ui-kit-vol1 | CC0 подтверждена license.txt; AI+code, бренд/логотип/обложка исключены |
| Kenney Game Icons | kenney_game-icons.zip | https://kenney.nl/assets/game-icons | CC0 подтверждена license.txt |
| 50 CC0 Retro / Synth SFX — rubberduck | 50-CC0-retro-synth-SFX.zip | https://opengameart.org/content/50-cc0-retro-synth-sfx | CC0 по названию/ранее найденной странице; в архиве нет отдельной лицензии |
| Synth Wave | Synth Wave.mp3 | https://opengameart.org/content/synth-wave | CC0 по предыдущему подбору, сохранить страницу и автора |
| Neon Sign Circuit | neon_sign_circuit_bpm145.ogg | https://opengameart.org/content/neon-sign-circuit | Страница помечена CC0. Автор указывает на сэмплы Ghosthack с отдельными условиями. Перед включением в открытые исходники подтвердить права или заменить трек. |
| Bebas Neue | ещё не загружен | https://fonts.google.com/specimen/Bebas+Neue | OFL ожидается; сохранить OFL.txt из официального скачивания |
| Teko | ещё не загружен | https://fonts.google.com/specimen/Teko | OFL ожидается; сохранить OFL.txt из официального скачивания |

CC0: https://creativecommons.org/publicdomain/zero/1.0/ . Сохранить подтверждения лицензий и кредиты авторов в THIRD_PARTY_NOTICES.md при импорте. Не включать обложки, ненужные исходники PSD/AI/EPS/Spine/XPF, а также неустановленные лицензии. Не копировать файлы шрифтов в документацию.

## 2. Manifest: графика
Пути относительно распакованного архива; шаблоны означают последовательности файлов, не literal path. Переносить только необходимое; сохранять исходные имена или записать mapping в Unity. 

| Пак | Исходный путь / имя | Использование |
|---|---|---|
| CraftPix | Merge Turrets/Png/Turrets/T{1..10}/T{n}-Shoot_{00..14}.png | 150 кадров 10 пушек |
| CraftPix | Merge Turrets/Png/Projectile/Projectile{1..3}.png | Пули |
| CraftPix | Merge Turrets/Png/Shoot Fx/Shoot-animation_{00..14}.png | Вспышка выстрела |
| CraftPix | Merge Turrets/Png/Explosion 1/*.png; Explosion 2/*.png | Взрывы, по необходимости |
| CraftPix | Merge Turrets/Png/User Interfaces/MoneyIcon.png; UpBar{0..3}.png | Валюта, запасные иконки |
| Spheres | coloredspheres/sphere-13.png, sphere-23.png, sphere-02.png, sphere-12.png, sphere-22.png | Номиналы 2,4,8,16,32 |
| Orb | Spnning Orb/Red/frame {1..6}.png | Бомба (опечатка Spnning — имя в архиве) |
| Glow | glowCircle.png | Запасной glow/shockwave |
| Particle | PNG (Transparent)/circle_01.png, circle_02.png, circle_03.png, circle_05.png | Glow/rings/particles |
| Particle | PNG (Transparent)/light_01.png, light_03.png, magic_03.png, spark_01.png, spark_02.png, star_06.png, trace_06.png, symbol_01.png | Feedback VFX |
| Wenrexa | PNG/MainPanel02.png, MainPanel03.png, TitlePanel02.png, Button11.png, Grid.png | Панели, disabled, фон |
| Late Night | late-night-ui-kit-vol1/png/cyan/ln-ui-button-round-cyan.png | Play / Continue |
| Late Night | late-night-ui-kit-vol1/png/green/ln-ui-button-round-green.png | Cannon Upgrade |
| Late Night | late-night-ui-kit-vol1/png/purple/ln-ui-button-round-purple.png | Ricochet Upgrade |
| Late Night | late-night-ui-kit-vol1/png/cyan/ln-ui-bar-0-cyan.png | Фон таймера, отдельный fill |
| Icons | PNG/White/2x/locked.png, unlocked.png, up.png, trophy.png, target.png, power.png, arrowLeft.png, arrowRight.png, cross.png | Иконки UI, по необходимости |

Прочее — не импортировать: 11–20 турели, враги CraftPix, фоны, альтернативные цвета Orb, неиспользуемые UI-элементы, архивы исходников. SFX/BGM точные имена — AUDIO_GUIDE.md.

## 3. Блокер CraftPix и порядок сдачи
ТЗ допускает бесплатные паки **с открытой лицензией** и требует репозиторий или архив проекта. Бесплатность CraftPix не доказывает соответствие этому требованию. Пока можно подготовить локальный visual preview с предоставленным архивом, но нельзя считать право на передачу исходников установленным. Не публиковать CraftPix-файлы, включая производные, без подтверждения допустимости конкретного использования; приватный репозиторий сам по себе не снимает вопрос.

Предпочтительный порядок: (1) уточнить у работодателя допустимость пакета с собственной лицензией и проверить право на передачу исходников у правообладателя; (2) если нет подтверждения — заменить CraftPix на CC0/разрешённую открытую графику или собственную AI-графику и обновить manifest; (3) если допускают локальный импорт из самостоятельно скачанного пакета, оформить инструкцию импорта без передачи защищённых файлов и получить согласие работодателя, что такой проект принимается. Не обходить лицензию переименованием или перекодированием. Не заявлять, что APK или исходники готовы, до выполнения этой проверки. Остальные открытые ассеты тоже проверить по списку.

## 4. Инвентаризация P0

- В корневом `_SourceAssets/` сохранены 3 972 файла без учёта Unity `.meta`. Там лежат распакованные изображения и аудио из manifest, включая CraftPix. Папка `Fonts` пуста. Исходные ZIP/7z, `glowCircle.png` и резервный `bomb.svg` в этой папке не найдены. Папка и её `.meta` исключены из Git.
- В сцене P0 используется собственный геометрический placeholder. Подключены штатные TMP Essentials из установленного uGUI, включая Liberation Sans с приложенным OFL. Локальные ассеты из `_SourceAssets` остаются отдельно от файлов сцены. [Уведомления о сторонних компонентах](../THIRD_PARTY_NOTICES.md)
- На страницах распространения подтверждена маркировка CC0 для [Colored Spheres](https://opengameart.org/content/colored-spheres), [Animated Orb](https://opengameart.org/content/powerup-animated-orb), [Kenney Particle Pack](https://kenney.nl/assets/particle-pack), [Kenney Game Icons](https://kenney.nl/assets/game-icons), [Wenrexa Minimalism SciFi](https://opengameart.org/content/assets-ui-minimalism-scifi), [Late Night UI Kit](https://lazyneonstudio.itch.io/late-night-ui-kit-vol1), [50 Retro / Synth SFX](https://opengameart.org/content/50-cc0-retro-synth-sfx) и [Synth Wave](https://opengameart.org/content/synth-wave). У Late Night брендинг, логотип и обложка исключены из CC0.
- Условия CraftPix для бесплатных наборов разрешают использование графики в игре и ограничивают передачу самого арта. Для открытых исходников действует блокер из раздела 3. [CraftPix File Licenses, § 2](https://craftpix.net/file-licenses/)
- Условия Ghosthack разрешают использовать сэмплы в составе музыкального трека и ограничивают распространение самих сэмплов. Для `Neon Sign Circuit` остаётся вопрос о передаче трека на условиях открытой лицензии, заявленной на странице публикации. [Комментарий автора трека](https://opengameart.org/content/neon-sign-circuit) · [Ghosthack FAQ](https://www.ghosthack.de/faq/)

## 5. Импорт P1

- В `Assets/_Project/Art/ColoredSpheres/` импортированы четыре PNG из набора athile. В `BallConfig` номиналам 2, 4, 8 и 16 назначены `sphere-13.png`, `sphere-23.png`, `sphere-02.png` и `sphere-12.png` соответственно. Лицензия CC0 указана на странице автора и в уведомлениях проекта. [Colored Spheres](https://opengameart.org/content/colored-spheres) · [THIRD_PARTY_NOTICES.md](../THIRD_PARTY_NOTICES.md)
- Для пушки, снарядов и HUD используются геометрия проекта и текущий TMP-шрифт. Источники остаются в корневом `_SourceAssets/`.

## 6. Импорт P2.1

- Для предварительного Ball Destroy импортирован один `PNG (Transparent)/spark_01.png` из локального `_SourceAssets/Graphics/` в `Assets/_Project/Art/Particles/`. SHA-256 файла совпал с исходником в официальном архиве. Настройки Unity — одиночный Sprite, прозрачность alpha, без mipmaps, максимальный размер 256 px. [Kenney Particle Pack](https://kenney.nl/assets/particle-pack) · [THIRD_PARTY_NOTICES.md](../THIRD_PARTY_NOTICES.md)

## 7. Импорт P3

- В `Assets/_Project/Art/BombOrb/` добавлены шесть кадров `Spnning Orb/Red/frame {1..6}.png`. Хеши SHA-256 совпали с архивом автора Joseph Crown. Импорт настроен как Sprite Single с прозрачностью, без mipmaps, максимум 512 px. [Animated Orb, CC0](https://opengameart.org/content/powerup-animated-orb) · [THIRD_PARTY_NOTICES.md](../THIRD_PARTY_NOTICES.md)

## 8. Импорт P5

| Набор | Импорт в Assets/_Project/Art/UI | Использование |
|---|---|---|
| Wenrexa Minimalism SciFi | Wenrexa/Grid.png, Wenrexa/MainPanel02.png | Слабая сетка меню, 9-slice технологическая обводка карточек |
| Late Night UI Kit Vol.1 | LateNight/ln-ui-button-round-cyan.png, ln-ui-button-round-green.png, ln-ui-button-round-purple.png | Основные действия, урон и рикошет |
| Kenney Game Icons | Kenney/locked.png, trophy.png, target.png, power.png, arrowRight.png из PNG/White/2x | Состояние рикошета, исход боя и карточки урона/скорострельности |
| Геометрия P5 | Procedural/Backdrop.png, Coin.png, Heart.png, Round.png, Solid.png | Фон, валюта, сердца, карточки и непрерывная шкала |

Три сторонних набора опубликованы под CC0 1.0. В Assets вошли только перечисленные PNG. Оригинальные архивы, CraftPix и брендинг Late Night остаются вне импорта. Проверка источников и авторство записаны в [THIRD_PARTY_NOTICES.md](../THIRD_PARTY_NOTICES.md). Liberation Sans сохранён, локальных Bebas Neue и Teko с OFL не было.

## 9. Локальный импорт P5.1

Источник — распакованный `_SourceAssets/Graphics/Merge Turrets/Png/` из Free Idle Turret Defense Asset Kit. В Unity в Edit Mode выберите **Tools → Merge Blast → Import Local CraftPix Art**. Для действующего Unity CLI та же операция доступна командой:

```powershell
unity command --project-path . script eval --code 'MergeBlast.Editor.LocalCraftPixImport.Run(); return "CraftPix imported";' --format json
```

| Источник | PNG | Назначение |
|---|---:|---|
| Turrets/T1–T10/Tn-Shoot_00–14.png | 150 | Модели T1–T10 и оригинальная отдача |
| Projectile/Projectile1–3.png | 3 | Снаряды с 0, 1 и 2 отражениями |
| Shoot Fx/Shoot-animation_00–14.png | 15 | Вспышка выстрела |
| Explosion 1/ExplosionFx-fx7_00–19.png | 20 | Короткий эффект несмертельного попадания |
| Explosion 2/ExplosionFx-Explossion_00–19.png | 20 | Локальный просмотр, вне Resources |
| User Interfaces/MoneyIcon.png | 1 | Монеты HUD, Meta и Results |

Импортёр копирует только 209 перечисленных PNG, проверяет полноту входных файлов и задаёт GUID из относительного целевого пути. Повторный импорт и развёртывание заново дают те же GUID. Метаданные импортированных файлов исключены из Git вместе с `Assets/ThirdParty/CraftPix/`. Ни сцена, ни ProgressionConfig не хранят ссылок на эти GUID. При отсутствии набора остаётся процедурная графика. UpBar не импортирован: шевроны не заменяют линейки прогрессии 10/10/2. [Набор и условия использования](https://craftpix.net/freebies/free-idle-turret-defense-asset-kit/) · [Лицензия CraftPix, § 2](https://craftpix.net/file-licenses/)

## 10. Графика Start P5.2

| Файлы в `Assets/_Project/Art/UI/Start/` | Назначение |
|---|---|
| `Chamber.png`, `LaunchDeck.png` | Фон камеры запуска и металлический подиум |
| `Wordmark.png` | Оригинальный логотип на основе Barlow Condensed Black Italic |
| `LaunchButton.png`, `PlayGlyph.png` | Поверхность кнопки и иконка PLAY |
| `Particle.png`, `OrbRing.png` | Свечение, декоративные частицы и обводки орбов |

Шрифт использован при изготовлении растрового логотипа. Файл шрифта в Unity не импортирован. Start использует ранее импортированные четыре спрайта Colored Spheres и локальный CraftPix для пушки и MoneyIcon. [Лицензии и авторство](../THIRD_PARTY_NOTICES.md)
