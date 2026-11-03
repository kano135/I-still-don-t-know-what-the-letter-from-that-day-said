using UnityEngine;
using UnityEngine.Rendering.Universal;

// 전등 스위치: 전체 조명을 켠다.
public class LightSwitch : MonoBehaviour
{
    public Light2D globalLight;
    public float onIntensity = 0.6f;

    public void TurnOn()
    {
        if (globalLight) globalLight.intensity = onIntensity;
    }
}
