using UnityEngine;
using UnityEngine.InputSystem;

public class BladeScript : MonoBehaviour
{
    public GameObject blade;
    public Key toggleKey = Key.UpArrow;
    public float extendSpeed = 0.1f;

    public AudioClip ignitionSound;
    public AudioClip shutdownSound;
    public AudioClip humSound;

    private AudioSource effectsSource;
    private AudioSource humSource;

    private bool weaponActive;
    private const float SCALE_MIN = 0f;
    private float scaleMax;
   private float scaleCurrent;
    private float localScaleX;
    private float localScaleZ;
    public Light bladeLight;
    public float lightIntensity = 2f;

    private void Awake()
    {
        localScaleX = transform.localScale.x;
        localScaleZ = transform.localScale.z;
        scaleMax = transform.localScale.y;
        scaleCurrent = scaleMax;
        weaponActive = true;

        effectsSource = gameObject.AddComponent<AudioSource>();
        effectsSource.playOnAwake = false;
        effectsSource.volume = 0.5f;

        humSource = gameObject.AddComponent<AudioSource>();
        humSource.playOnAwake = false;
        humSource.loop = true;
        humSource.volume = 0.2f;
        humSource.clip = humSound;
    }

    private void Start()
    {
        if (humSound != null)
            humSource.Play();
    }

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current[toggleKey].wasPressedThisFrame)
        {
            weaponActive = !weaponActive;

            effectsSource.Stop();

            AudioClip sound = weaponActive ? ignitionSound : shutdownSound;

            if (sound != null)
                effectsSource.PlayOneShot(sound);

            if (weaponActive && humSound != null)
                humSource.Play();
            else
                humSource.Stop();
        }

        float targetScale = weaponActive ? scaleMax : SCALE_MIN;

        float duration = !weaponActive && shutdownSound != null
            ? shutdownSound.length
            : extendSpeed;

        float speed = scaleMax / Mathf.Max(duration, 0.01f);

        scaleCurrent = Mathf.MoveTowards(
            scaleCurrent,
            targetScale,
            speed * Time.deltaTime
        );

        transform.localScale = new Vector3(
            localScaleX,
            scaleCurrent,
            localScaleZ
        );

        if (blade.activeSelf != (scaleCurrent > SCALE_MIN))
            blade.SetActive(scaleCurrent > SCALE_MIN);

        if (bladeLight != null)
        {
            float extension = scaleMax > 0f ? scaleCurrent / scaleMax : 0f;
            bladeLight.intensity = lightIntensity * extension;
            bladeLight.enabled = extension > 0f;
        }
    }
}