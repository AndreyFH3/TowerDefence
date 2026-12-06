# Tower Defence

Прототип tower defence на Unity 6000.5.1f1. Игровой C#-код находится в [Assets/Data/Scripts](../Assets/Data/Scripts). Документация описывает исходники, объявления сборок и зависимости. Сцены, префабы и значения в Inspector в этом обзоре не проверялись.

## Карта папок

| Папка в `Assets/Data/Scripts` | Где читать |
| --- | --- |
| Корень, `Installers`, `LoadingScreen` | [Запуск и зависимости](Startup.md) |
| `MainScene`, `LevelsInfo`, `PlayerData`, `EditorScripts` | [Меню, уровни и прогресс](MenuAndLevels.md) |
| `BattleScene`, `SignalBus` | [Боевой цикл, поле, башни и враги](BattleScene.md) |
| `SoundController` | [Звуковая подсистема](SoundController.md) |

[Отчёт по ревью и ручной прогон после изменений](ManualVerification.md).

## Как читать код

- Начни с installer нужного модуля. Он показывает, что создаёт Zenject, что берётся из иерархии Unity и какие зависимости выбираются по ID.
- MVP используется для части UI. Боевые экземпляры врагов и башен состоят из конфигурации, модели состояния и Unity-представления. Правила и время боя координирует `BattleManager`.
- За состоянием боя иди в `BattleManager`. За данными конкретного уровня иди от `LevelSceneInfo.LevelId` к `LevelInfoContainer`, за сохранением прохождения — в `CompanyProgress`.
- При изменении боя сверяй порядок спауна, движения, атак и фиксации исхода. При изменении UI и переходов проверяй отписку от событий и зависимость от игрового времени.

## Зависимости и границы кода

- [Assets/Plugins/Zenject](../Assets/Plugins/Zenject) содержит сторонний исходный код Zenject. `Source` реализует контейнер, фабрики и жизненный цикл, а `OptionalExtras` включает сигналы, тестовый инструментарий, тесты библиотеки, примеры и инструменты редактора.
- [Packages/manifest.json](../Packages/manifest.json) фиксирует Git-тег UniTask `2.5.11`. Этот релиз обновляет TreeView в UniTask Tracker для совместимости с Unity 6.5. Там же объявлены пакеты Unity, включая uGUI, URP и Test Framework.
- У `Assets/Data/Scripts` нет собственного `.asmdef`. Тесты в `Assets/Plugins/Zenject` относятся к Zenject. Отдельных тестов игровой логики в дереве исходников не обнаружено.
