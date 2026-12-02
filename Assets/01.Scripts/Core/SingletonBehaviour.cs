using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class SingletonBehaviour<T> : MonoBehaviour where T : SingletonBehaviour<T>
{
    private static T _instance;

    /// 등록 전에 접근하면 씬에서 찾아 반환한다. 씬에 없으면 null을 반환하고 경고를 남긴다(타입별 1회).
    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<T>();

                if (_instance == null)
                {
                    SingletonLog.WarnMissing(typeof(T));
                }
            }

            return _instance;
        }
    }

    /// 씬 전환 후에도 유지할지 여부.
    protected virtual bool Persistent => false;

    /// 중복 인스턴스면 true. Start/OnEnable 등 Awake 밖에서 초기화하는 자식은 true일 때 건너뛴다.
    protected bool IsDuplicate { get; private set; }

    /// 자식 클래스에서 Awake()를 새로 정의하지 말 것 (싱글톤 등록이 실행되지 않는다). 초기화는 OnAwake()를 override 한다.
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            IsDuplicate = true;
            Destroy(gameObject);
            return;
        }

        _instance = (T)this;
        SingletonLog.ClearMissing(typeof(T));

        if (Persistent)
        {
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
        }

        OnAwake();
    }

    /// 싱글톤 등록이 끝난 뒤 호출된다. 중복 인스턴스에서는 호출되지 않는다.
    protected virtual void OnAwake()
    {
    }

    protected virtual void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }
}

/// 싱글톤을 찾지 못했을 때의 경고를 타입별로 한 번만 남기기 위한 상태.
/// 제네릭 클래스의 static은 타입마다 따로 생겨 일괄 초기화가 어려우므로 여기서 모아 관리한다.
internal static class SingletonLog
{
    private static readonly HashSet<Type> Warned = new();
    private static bool _isQuitting;

    // 도메인 리로드를 끈 상태로 Play 해도 이전 Play의 상태가 남지 않도록 초기화
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        Warned.Clear();
        _isQuitting = false;
        Application.quitting -= HandleQuitting;
        Application.quitting += HandleQuitting;
    }

    private static void HandleQuitting() => _isQuitting = true;

    public static void WarnMissing(Type type)
    {
        // 종료 중에는 싱글톤이 먼저 파괴되어 찾지 못하는 것이 정상
        if (_isQuitting || !Warned.Add(type)) return;

        Debug.LogWarning($"[Singleton] 씬에서 {type.Name}을(를) 찾지 못해 null을 반환합니다. " +
                         "씬에 배치되어 있는지, 오브젝트와 컴포넌트가 활성화되어 있는지 확인하세요.");
    }

    // 다시 등록되면 이후 사라졌을 때 다시 경고하도록 기록을 지운다
    public static void ClearMissing(Type type) => Warned.Remove(type);
}
