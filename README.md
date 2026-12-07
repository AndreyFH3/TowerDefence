# Tower Defence Lite

2D tower defence на Unity и C#. Игрок защищает лесную заставу от волн големов, строит и улучшает башни и использует разницу между пушечными, огненными и водными атаками.

В демо три миссии на общей карте. У каждой свой набор волн, а победа открывает следующий рубеж.

## Геймплей

![Фрагмент боя в Tower Defence Lite. Големы идут по дороге, а пушка, огненная и водная башни защищают заставу.](ProjectDocs/media/battle-updated-hud.gif)

[Открыть скриншот боя](ProjectDocs/media/battle-updated-hud.png)

| Главное меню | Выбор миссии |
| --- | --- |
| ![Главное меню с лесной заставой и кнопками](ProjectDocs/media/menu.png) | ![Окно выбора одного из трёх рубежей](ProjectDocs/media/level-select.png) |

## Что можно посмотреть в коде

| Механика | Как реализована | Где смотреть |
| --- | --- | --- |
| Волны и исход боя | Один фиксированный шаг обрабатывает спаун, перемещение, урон ядру и атаки. Волна завершается после появления всех врагов и ухода последнего активного врага с поля. | [BattleManager.cs](Assets/Data/Scripts/BattleScene/Managers/BattleManager.cs) |
| Башни и баланс | Характеристики и цены лежат в ScriptableObject. У каждого типа башни в Inspector можно выбрать приоритет цели. Поиск проходит по врагам в радиусе за один проход. | [TowerData.cs](Assets/Data/Scripts/BattleScene/Tower/TowerData.cs), [TowersData.asset](Assets/Data/ScriptableObjects/TowersData.asset) |
| Подача боя | Ворота открываются перед спауном и закрываются, когда последний голем отошёл. Урон рассчитывается в боевом шаге, а короткий перелёт, вспышка и реакция цели синхронизированы в представлениях. | [BattleGateView.cs](Assets/Data/Scripts/BattleScene/SceneInfo/BattleGateView.cs), [TowerView.cs](Assets/Data/Scripts/BattleScene/Tower/mvp/TowerView.cs), [EnemyView.cs](Assets/Data/Scripts/BattleScene/Enemies/mvp/EnemyView.cs) |
| Запуск и интерфейс | Zenject связывает боевой контекст и фабрики. В части UI используется MVP. UniTask используется для загрузки сцен с индикатором прогресса. | [BattleSceneInstaller.cs](Assets/Data/Scripts/Installers/BattleSceneInstaller.cs), [LoadingScreenModel.cs](Assets/Data/Scripts/LoadingScreen/LoadingScreenModel.cs) |

Графика окружения, персонажей и интерфейса создана с помощью ImageGen и интегрирована в Unity. Скриншоты сняты в Game View.

## Сборка и запуск

Автор собрал игру под Windows, запустил сборку и вручную проверил геймплей. Во время прогона проблем не обнаружил.

1. Склонируйте репозиторий и откройте его в Unity **6000.5.1f1**. Дождитесь импорта пакетов.
2. Откройте [BootstrapScene](Assets/Scenes/BootstrapScene.unity) и нажмите **Play**.
3. Выберите первый рубеж. Нажмите на каменную площадку, купите башню и запустите волну.

[Документация проекта](ProjectDocs/README.md) · [Ручная проверка](ProjectDocs/ManualVerification.md) · [Лицензия](LICENSE)
