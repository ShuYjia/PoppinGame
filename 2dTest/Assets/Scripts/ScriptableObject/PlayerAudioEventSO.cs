using UnityEngine;
using UnityEngine.Events; 
[CreateAssetMenu(menuName ="Event/PlayAudioEventSO")]
public class PlayerAudioEventSO : ScriptableObject
{
    public UnityAction<AudioClip> OnEventRaised;
    public void RaiseEvent(AudioClip clip)
    {
        OnEventRaised?.Invoke(clip);
    }
}
