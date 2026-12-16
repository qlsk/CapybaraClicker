using System;

// 진행 데이터 불러오기를 몇 번 다시 시도하고, 몇 번째 재시도 전에 얼마나 기다릴지 정하는 규칙.
public static class LoadRetryPolicy
{
    // 첫 시도가 실패한 뒤 다시 시도하는 횟수.
    public const int MaxRetryCount = 3;

    // 첫 번째 재시도 전에 기다리는 시간(초). 재시도할 때마다 두 배가 된다.
    private const float FirstDelaySeconds = 1f;

    public static float GetDelaySeconds(int retryNumber)
    {
        // 재시도 번호는 1부터 최대 재시도 횟수까지다.
        if (retryNumber < 1 || retryNumber > MaxRetryCount)
        {
            throw new ArgumentOutOfRangeException(nameof(retryNumber), retryNumber, $"재시도 번호는 1부터 {MaxRetryCount}까지입니다.");
        }

        // 1번째는 1초, 2번째는 2초, 3번째는 4초를 기다린다.
        return FirstDelaySeconds * (1 << (retryNumber - 1));
    }
}
