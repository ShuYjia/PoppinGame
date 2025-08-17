using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
[CreateAssetMenu(menuName = "Event/PowerEventSO")]
public class PowerEventSO : ScriptableObject
{
    public UnityAction<PlayerCharacter> OnEventPower;
    public void RaiseEvent(PlayerCharacter character)
    {
        OnEventPower?.Invoke(character);
    }
}