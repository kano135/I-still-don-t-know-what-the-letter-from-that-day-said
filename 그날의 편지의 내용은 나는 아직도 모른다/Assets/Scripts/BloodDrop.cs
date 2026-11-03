using System.Collections.Generic;
using UnityEngine;

// 핏자국. 경비원이 보면 따라온다.
public class BloodDrop : MonoBehaviour
{
    public static readonly List<BloodDrop> All = new List<BloodDrop>();

    void OnEnable() => All.Add(this);
    void OnDisable() => All.Remove(this);
}
