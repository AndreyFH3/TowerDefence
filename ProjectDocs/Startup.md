# Запуск и зависимости

Исходники находятся в [Assets/Data/Scripts](../Assets/Data/Scripts).

## Корень

- `GameIniter.InitGame` через `[Inject]` запрашивает загрузку Bootstrap, ждёт три секунды и запрашивает загрузку меню. Эта задержка начинается сразу после запроса загрузки Bootstrap.
- `CameraSetter.Awake` присваивает `Camera.main` полю `worldCamera` указанного Canvas.

## Installers

| Installer | Что связывает |
| --- | --- |
| `GameInstaller` | Загрузочный экран, `GameIniter`, общий `LevelSceneInfo`, экземпляр `CompanyProgress` из сохранения, Zenject SignalBus и звуковую подсистему |
| `GlobalConfigInstaller` | Назначенные экземпляры ScriptableObject-каталогов уровней, башен, врагов и звуков |
| `MainMenuInstaller` | MVP главного меню и фабрики окна выбора уровня и отдельных карточек |
| `BattleSceneInstaller` | Менеджер боя, кошелёк, главное ядро, боевой UI, окна паузы и результата, фабрики поля и точек постройки, представления врагов и башен, сигналы паузы |

`BattleSceneInstaller` регистрирует фабрики поля с ID `LEVEL_1`, `LEVEL_2`, `LEVEL_3`. Представления врагов и башен разрешаются по строковому значению `EnemyType` и `BulletType`. Часть представлений берётся из иерархии через `FromComponentInHierarchy`, остальные создаются из ссылок, объявленных в installer.

## LoadingScreen

`LoadingScreenPresenter` предоставляет методы перехода и обновляет `LoadingScreenView` по событиям модели. `LoadingScreenModel` вызывает `ZenjectSceneLoader.LoadSceneAsync` с именами `BootstrapScene`, `MenuScene` или `BattleScene` и передаёт прогресс до окончания операции. При исключении загрузчик пишет сообщение в лог. Событие завершения вызывается только при успешном проходе цикла.

Перед запуском боя вызывающий код записывает идентификатор уровня в общий `LevelSceneInfo.LevelId`. Подробности переходов из меню описаны в [MenuAndLevels.md](MenuAndLevels.md).
