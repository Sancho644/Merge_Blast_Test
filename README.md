# Merge Blast: Overload

Вертикальная 2D-аркада для Android на стыке Ball Blast и 2048. Переживите 75 секунд с тремя сердцами, используйте слияния в свою пользу и улучшайте пушку между боями.

- Пушка стреляет автоматически. Горизонтальный свайп или перетаскивание мышью перемещает её.
- Шары одинакового номинала сливаются при столкновении. Два шара 16 вызывают Overload с уроном по области и бонусом в 64 монеты.
- Нажмите на Bomb Ball до окончания таймера. Уничтоженный Shield Ball восстанавливает защиту до двух зарядов.
- Монеты из боя тратятся на урон пушки, скорострельность и рикошеты. Ricochet I открывается на T5, Ricochet II на T10. Купленные улучшения влияют на сложность следующего боя.

## Запуск в Unity

1. Откройте проект в Unity `6000.6.7f1`. Для Android установите Android Build Support вместе с SDK, NDK и OpenJDK через Unity Hub.
2. Откройте `Assets/_Project/Scenes/Main.unity` и нажмите Play. В Game View выберите 1080×1920 или 1080×2400.
3. Для оригинальной графики распакуйте Free Idle Turret Defense Asset Kit так, чтобы папка `Turrets` находилась в `_SourceAssets/Graphics/Merge Turrets/Png/`. В Edit Mode выберите **Tools → Merge Blast → Import Local CraftPix Art**.
4. Для боевой музыки положите `neon_sign_circuit_bpm145.ogg` в `_SourceAssets/Audio/` и выберите **Tools → Merge Blast → Import Local Battle Music**.

Репозиторий открывается с резервной графикой и музыкальной петлёй меню, если локальные наборы отсутствуют. Исходные архивы и локальные CraftPix и Neon Sign Circuit не отслеживаются Git.

## Сборка и установка APK

В Edit Mode выберите **Tools → Merge Blast → Build Android Release**. Команда соберёт только Main и при необходимости импортирует локальные ресурсы из указанных выше папок. Выходной файл — `Builds/Android/MergeBlastOverload.apk`. Настройки сборки — версия 1.0.0, ARM64, портретный режим, целевые 60 FPS, Development Build выключен.

APK устанавливается по кабелю командой `adb install -r Builds/Android/MergeBlastOverload.apk` или открытием файла на устройстве. Минимальная версия — Android 8.0 (API 26). Сборка для тестового задания подписывается отладочным ключом Unity. Для выпуска через магазин нужна отдельная подпись.

## Ресурсы и инструменты

- Изображения — CraftPix Free Idle Turret Defense Asset Kit, Colored Spheres, Animated Orb, Kenney Particle Pack и Game Icons, Wenrexa Minimalism SciFi, Late Night UI Kit и оригинальные элементы Start.
- Шрифты — Liberation Sans и Barlow Condensed Black Italic в растровом логотипе.
- Звук — 50 Retro / Synth SFX, Synth Wave в меню и Neon Sign Circuit в бою.
- ChatGPT помогал с формулировкой концепции и спецификаций. Codex использован для реализации C#, настройки Unity, проверок и сборки. Измеренные интервалы по этапам указаны в TASKS. Общий чистый интервал отдельно не измерялся.

Источники и уведомления: [ASSET_LIST](docs/ASSET_LIST.md) · [THIRD_PARTY_NOTICES](THIRD_PARTY_NOTICES.md) · [AUDIO_GUIDE](docs/AUDIO_GUIDE.md).

## Ограничения

Прогресс живёт до закрытия приложения. Этапы P5.3–P5.5 пропущены, P6 ограничен базовым аудио. Громкость настроена через AudioSource, отдельный AudioMixer ещё не создан. Физическое Android-устройство не было подключено во время финальной проверки. [Результаты проверок и время](docs/TASKS.md) · [Дизайн-записка](docs/DESIGN_NOTE.md)
