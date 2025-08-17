using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PlayerCharacter : Character
{
    public float currentPower;
    public float maxpower = 100;
    public float raiseSpeed=2;
    public UnityEvent<PlayerCharacter> OnPowerChange;
    public override void Start()
    {
        currentPower = maxpower;
        base.Start();

        OnPowerChange?.Invoke(this);
    }
    public bool ChangePower(float changeValue)
    {
        if(currentPower+changeValue<=0)
            return false;
        currentPower=(currentPower+changeValue)>maxpower?maxpower:currentPower+changeValue;
        OnPowerChange?.Invoke(this);
    //    Debug.Log("a");
        return true;
    }
    public override void Update()
    {
        base.Update();
    }
    private void FixedUpdate()
    {
        if (currentPower < maxpower)
        {
            ChangePower(Time.deltaTime*raiseSpeed);

        }
            

        
    }
}
