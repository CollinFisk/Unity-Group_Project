using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;


public class CameraShake : MonoBehaviour
{
    private PlayerController player;
    private CinemachineCamera cinemachineCamera;
    private CinemachineBasicMultiChannelPerlin ShakeController;
    public float shakeTimer;
    public float intensity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        cinemachineCamera = GetComponent<CinemachineCamera>();
        ShakeController = cinemachineCamera.transform.GetComponent<CinemachineBasicMultiChannelPerlin>();
    }
    void Update()
    {
        ShakeController.AmplitudeGain = intensity;
        ShakeController.FrequencyGain = shakeTimer;
        if (shakeTimer > 0)
        {
            shakeTimer -= Time.smoothDeltaTime;
            if (shakeTimer <= 0f)
            {
                shakeTimer = 0f;
            }
        }
    }


    public void StartShakeCamera()
    {

        Invoke(nameof(StopShakeCamera), shakeTimer);

    }
    public void StopShakeCamera()
    {
        intensity = 0f;
    }

}
