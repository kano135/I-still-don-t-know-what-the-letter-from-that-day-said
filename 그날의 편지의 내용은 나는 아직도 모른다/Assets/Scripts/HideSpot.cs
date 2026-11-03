using UnityEngine;

// 숨는 곳 (사물함, 침대 밑, 커튼). E 로 들어가고 E 로 나온다. 숨어 있으면 발견되지 않는다.
public class HideSpot : MonoBehaviour, IInteractable
{
    public void Interact(PlayerController player)
    {
        Sound.Play("숨기");
        player.SetHidden(player.IsHidden ? null : this);
    }
}
