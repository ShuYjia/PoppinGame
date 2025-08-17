using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class UIMangager : MonoBehaviour
{
    public PlayerStateBar playerStateBar;
    [Header("ÊÂ¼þ¼àÌý")]
    public CharacterEventSO healthEvent;
    public PowerEventSO powerEvent;
    private void OnEnable()
    {
        healthEvent.OnEventRaised += OnHealthEvent;
        powerEvent.OnEventPower += OnPowerChange;
    }
    private void OnDisable()
    {
        healthEvent.OnEventRaised -= OnHealthEvent;
        powerEvent.OnEventPower -= OnPowerChange;
    }

    private void OnHealthEvent(Character character)
    {
        playerStateBar.OnHealthChange(character.currentHealth/character.maxHealth);

    }
    private void OnPowerChange(PlayerCharacter character)
    {
        playerStateBar.OnPowerChange(character.currentPower / character.maxpower);
   //     Debug.Log("b");
    }
}
