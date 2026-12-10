using UnityEngine;
using UnityEngine.UI;

public class VolumeSetting : MonoBehaviour
{
    [SerializeField] private Toggle soundsToggle;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Image soundIcon;

    [SerializeField] private Sprite soundOn;
    [SerializeField] private Sprite soundOff;

    [Header("All Audio")]
    [SerializeField] private AudioSource[] audioSources;

    [Header("Background Music")]
    [SerializeField] private AudioSource[] BGM;

    [Header("Sound Effect")]
    [SerializeField] private AudioSource[] SFX;

    void Start()
    {
        //Add listener for when the state of the Toggle changes, to take action
        soundsToggle.onValueChanged.AddListener(OnToggleValueChanged);
        volumeSlider.onValueChanged.AddListener(OnSliderValueChanged);
    }

    private void OnToggleValueChanged(bool change)
    {
        foreach (AudioSource item in audioSources)
        {
            item.mute = change;     //volume on off mute
            if (change)
            {
                soundIcon.sprite = soundOff;
            }
            else
            {
                soundIcon.sprite = soundOn;
            }
        }
    }

    private void OnSliderValueChanged(float newValue)
    {
        foreach (AudioSource item in audioSources)
        {
            item.volume = newValue;     //volume slider
        }
    }
}
