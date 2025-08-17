using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class PlayerStateBar : MonoBehaviour
{
    public Image healthImage;
    public Image healthDelayImage;
    public Image powerImage;
    public float delaySpeed=1;
    public void OnHealthChange(float persentage)
    {
        healthImage.fillAmount = persentage;
    }
    public void OnPowerChange(float persentage)
    {
        powerImage.fillAmount = persentage;
    }
    private void Update()
    {
        if (healthDelayImage.fillAmount > healthImage.fillAmount)
           { healthDelayImage.fillAmount -= Time.deltaTime*delaySpeed;
        }
    }
}
