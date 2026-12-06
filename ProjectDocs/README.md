# Tower Defence

Прототип tower defence на Unity 6000.1.2f1. Игровой C#-код находится в [Assets/Data/Scripts](../Assets/Data/Scripts). Этот обзор основан на 66 игровых скриптах, объявлениях сборок и конфигурации зависимостей. Сцены, префабы и значения в Inspector не проверялись. Unity и Play Mode не запускались.

## Карта папок

| Папка в `Assets/Data/Scripts` | Где читать |
| --- | --- |
| Корень, `Installers`, `LoadingScreen` | [Запуск и зависимости](Startup.md) |
| `MainScene`, `LevelsInfo`, `PlayerData`, `EditorScripts` | [Меню, уровни и прогресс](MenuAndLevels.md) |
| `BattleScene`, `SignalBus` | [Боевой цикл, поле, башни и враги](BattleScene.md) |
| `SoundController` | [Звуковая подсистема](SoundController.md) |

## Как читать код

- Начни с installer нужного модуля. Он показывает, что создаёт Zenject, что берётся из иерархии Unity и какие зависимости выбираются по ID.
- Типичная связка MVP состоит из `MonoBehaviour`-представления, модели состояния и презентера, который подписывается на события и связывает их с UI или игровым циклом. В части модулей презентер также содержит асинхронную логику.
- За состоянием боя иди в `BattleManager`. За данными конкретного уровня иди от `LevelSceneInfo.LevelId` к `LevelInfoContainer`, за сохранением прохождения — в `CompanyProgress`.
- Обращай внимание на порядок вызовов `System.Action`, отписку при уничтожении объектов и выбор scaled или unscaled времени в UniTask. Эти детали влияют на волны, паузу и переходы.

## Зависимости и границы кода

- [Assets/Plugins/Zenject](../Assets/Plugins/Zenject) содержит сторонний исходный код Zenject. `Source` реализует контейнер, фабрики и жизненный цикл, а `OptionalExtras` включает сигналы, тестовый инструментарий, тесты библиотеки, примеры и инструменты редактора.
- [Packages/manifest.json](../Packages/manifest.json) объявляет UniTask как Git-зависимость, а также пакеты Unity, включая uGUI, URP и Test Framework.
- У `Assets/Data/Scripts` нет собственного `.asmdef`. Тесты в `Assets/Plugins/Zenject` относятся к Zenject. Отдельных тестов игровой логики в дереве исходников не обнаружено.
