using UnityEngine;

public class TimerItemcript : MonoBehaviour
{
    [Header("Item Config")]
    public float timeModifier = 10f;

    [Header("Visual Animation")]
    public float rotationSpeed = 90f;

    [Header("Audio")]
    public AudioSource sfxSource;
    public AudioClip pickupSound;

    void Update()
    {
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            TimerScript timer = FindAnyObjectByType<TimerScript>();

            if (timer != null)
            {
                timer.ModifyTime(timeModifier);
            }

            if (pickupSound != null)
            {
                if (sfxSource != null)
                {
                    sfxSource.PlayOneShot(pickupSound);
                }
                else
                {
                    float sfxVol = PlayerPrefs.GetFloat("SFXVolume", 0.5f);
                    AudioSource.PlayClipAtPoint(pickupSound, transform.position, sfxVol);
                }
            }

            Destroy(gameObject);
        }
    }
}
