using System;
using Cysharp.Threading.Tasks;
using Levels;
using UnityEngine;
using Zenject;

namespace Game.Core
{
    public class LoadingScreenModel
    {
        private readonly ZenjectSceneLoader _sceneLoader;
        private readonly LevelSceneInfo _level;
        private bool _loading;

        public event Action OnSceneLoadStart;
        public event Action OnSceneLoadFinish;
        public event Action<float> OnSceneLoad;

        public LoadingScreenModel(ZenjectSceneLoader sceneLoader, LevelSceneInfo level)
        {
            _sceneLoader = sceneLoader;
            _level = level;
        }

        public UniTask<bool> LoadBootstrapSceneAsync() => LoadScene("BootstrapScene");
        public UniTask<bool> LoadBaseSceneAsync() => LoadScene("MenuScene");
        public async UniTask<bool> LoadBattleSceneAsync(string levelId)
        {
            if (_loading || string.IsNullOrEmpty(levelId))
                return false;

            string previousLevel = _level.LevelId;
            _level.LevelId = levelId;
            if (await LoadScene("BattleScene"))
                return true;

            _level.LevelId = previousLevel;
            return false;
        }

        private async UniTask<bool> LoadScene(string sceneName)
        {
            if (_loading)
                return false;

            _loading = true;
            try
            {
                OnSceneLoadStart?.Invoke();
                var operation = _sceneLoader.LoadSceneAsync(sceneName);
                while (!operation.isDone)
                {
                    OnSceneLoad?.Invoke(Mathf.Clamp01(operation.progress / 0.9f));
                    await UniTask.Yield(PlayerLoopTiming.Update);
                }

                OnSceneLoad?.Invoke(1);
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError($"Could not load scene '{sceneName}'. {exception}");
                return false;
            }
            finally
            {
                _loading = false;
                OnSceneLoadFinish?.Invoke();
            }
        }
    }
}
