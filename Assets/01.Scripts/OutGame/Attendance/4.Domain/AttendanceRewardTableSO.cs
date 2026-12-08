using System;
using System.Collections.Generic;
using UnityEngine;

// 출석 보상(AttendanceReward) 7칸을 담는 ScriptableObject 테이블.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    [SerializeField] private List<AttendanceReward> _rewards = new List<AttendanceReward>();

    // 구현 전 껍데기: Green 단계에서 채운다.
    public IReadOnlyList<AttendanceReward> Rewards => throw new NotImplementedException();
}
