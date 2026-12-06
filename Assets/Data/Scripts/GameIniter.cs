using Cysharp.Threading.Tasks;
using Game.Core;
using Zenject;

public class GameIniter : IInitializable
{
    private readonly LoadingScreenPresenter _loading;

    public GameIniter(LoadingScreenPresenter loading)
    {
        _loading = loading;
    }

    public void Initialize() => StartGame().Forget();

    private async UniTask StartGame()
    {
        if (!await _loading.LoadBootstrap())
            return;

        await UniTask.WaitForSeconds(3, ignoreTimeScale: true);
        _loading.LoadBaseScene();
    }
}
