using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 서버에서 진행 데이터를 불러와 재화·업그레이드 매니저가 쓸 저장소로 들고 있는 매니저.
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private ServerPlayerDataRepository _repository;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    protected override bool Persistent => true;

    public async UniTask LoadAsync()
    {
        // 첫 시도에 더해 재시도 횟수만큼 다시 불러온다.
        for (int retryNumber = 0; ; retryNumber++)
        {
            // 재시도라면 규칙의 대기 시간만큼 기다린 뒤 다시 요청한다.
            if (retryNumber > 0)
            {
                float delaySeconds = LoadRetryPolicy.GetDelaySeconds(retryNumber);
                Debug.LogWarning($"[{nameof(PlayerDataManager)}] {delaySeconds}초 뒤 진행 데이터를 다시 불러옵니다. ({retryNumber}/{LoadRetryPolicy.MaxRetryCount})");
                await UniTask.Delay(TimeSpan.FromSeconds(delaySeconds));
            }

            try
            {
                // 데이터를 모두 읽은 뒤 두 매니저에 같은 저장소를 넘긴다.
                ServerPlayerDataRepository repository = new ServerPlayerDataRepository(AccountManager.Instance.AccessToken);
                await repository.LoadAsync();
                _repository = repository;
                return;
            }
            catch (InvalidOperationException) when (retryNumber < LoadRetryPolicy.MaxRetryCount)
            {
                // 재시도가 남았으면 실패를 삼키고 다음 시도로 넘어간다. 다 쓰면 예외가 그대로 나간다.
            }
        }
    }

    public async UniTask SaveAsync()
    {
        // 불러온 저장소가 없으면 보낼 것이 없다.
        if (_repository == null) return;

        // 재화와 업그레이드가 함께 담긴 진행 데이터를 서버에 한 번 보낸다.
        await _repository.SendAsync();
    }
}
