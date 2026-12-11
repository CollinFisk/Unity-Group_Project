using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;


public class CameraShake : MonoBehaviour
{
    public FirstBoss boss;
    public Transform bosscam; 
    private PlayerController player;
    private CinemachineCamera cinemachineCamera;
    private CinemachineBasicMultiChannelPerlin ShakeController;
    public float shakeTimer;
    public float intensity;
    public float currentZoom;
    public float targetZoom;
    public float zoomSpeed;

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
        if (boss.bossStart)
        {
            targetZoom = 12f;
            cinemachineCamera.Target.TrackingTarget = bosscam;
        }
        else
        {
            targetZoom = 5.5F;
            cinemachineCamera.Target.TrackingTarget = player.transform;

        }

            cinemachineCamera.Lens.OrthographicSize = currentZoom;
        if (targetZoom < currentZoom)
        {
            currentZoom -= zoomSpeed;

        }
        if (targetZoom > currentZoom)
        {
            currentZoom += zoomSpeed;
        }
    }
    //-281.9902 y. 58.07191. Lens 12. 

    public void StartShakeCamera()
    {

        Invoke(nameof(StopShakeCamera), shakeTimer);

    }
    public void StopShakeCamera()
    {
        intensity = 0f;
    }

}
