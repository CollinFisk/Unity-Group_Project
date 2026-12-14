using NUnit.Framework;
using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Audio;
public class SettingsMenu : MonoBehaviour
{
    public AudioMixer audioMixer;
    public AudioSource audioSource;
    public Dropdown resolutionDropdown;
    Resolution[] resolutions;
    
   

    void Start()
    {
        resolutions = Screen.resolutions;

        resolutionDropdown.ClearOptions();

        List<string> options = new List<string>();
        

        int currentResolutionIndex = 0;
        for (int i = 0; i < resolutions.Length; i++)

        {
            string option = resolutions[i].width + "x" + resolutions[i].height;
            options.Add(option);
            if (resolutions[i].width == Screen.currentResolution.width && resolutions[i].height == Screen.currentResolution.height)
            {
                currentResolutionIndex = i;
            }
        }
        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = currentResolutionIndex;
        resolutionDropdown.RefreshShownValue();
    }

    private object List<T>(Resolution[] resolutions)
    {
        throw new NotImplementedException();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetGraphics (int graphics)
    {
        QualitySettings.SetQualityLevel(graphics);
    }    

    public void SetFullscreen (bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;

    }
    public void SetResolution (int resolutionIndex)
    {
        Resolution resolution = resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
    }
    public void SetVolume (float volume)
    {
        audioMixer.SetFloat("MasterAudio", volume);
    }
    public void SFXPress()
    {
        audioSource.Play();
    }
}
