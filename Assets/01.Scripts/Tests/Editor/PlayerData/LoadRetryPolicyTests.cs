using System;
using NUnit.Framework;

// 진행 데이터 불러오기 재시도 횟수와 재시도별 대기 시간이 규칙대로인지 확인하는 테스트.
public class LoadRetryPolicyTests
{
    [Test]
    public void 최대_재시도_횟수는_3이다()
    {
        // 확인: 첫 시도 뒤 3번 다시 시도해야 한다.
        Assert.That(LoadRetryPolicy.MaxRetryCount, Is.EqualTo(3));
    }

    [TestCase(1, 1f)]
    [TestCase(2, 2f)]
    [TestCase(3, 4f)]
    public void 재시도할수록_대기_시간이_1초부터_두_배가_된다(int retryNumber, float expectedSeconds)
    {
        // 실행: 재시도 번호의 대기 시간을 묻는다.
        float seconds = LoadRetryPolicy.GetDelaySeconds(retryNumber);

        // 확인: 1초, 2초, 4초여야 한다.
        Assert.That(seconds, Is.EqualTo(expectedSeconds));
    }

    [TestCase(0)]
    [TestCase(4)]
    [TestCase(-1)]
    public void 재시도_번호가_1부터_3_밖이면_ArgumentOutOfRangeException을_던진다(int retryNumber)
    {
        // 실행과 확인: 범위 밖 번호를 물으면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => LoadRetryPolicy.GetDelaySeconds(retryNumber));
    }
}
