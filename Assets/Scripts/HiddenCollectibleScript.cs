using UnityEngine;
using TMPro;

public class HiddenCollectibleScript : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI secretsTMP;

    [Header("Configuration")]
    public int totalInLevel = 3;

    [Header("Audio")]
    public AudioSource sfxSource;
    public AudioClip pickupSound;

    private bool isCollected = false;

    void Awake()
    {
        TimeRecordScript.collectiblesInCurrentRun = 0;
    }

    void Start()
    {
        if (secretsTMP != null)
        {
            secretsTMP.text = "Secrets: 0 / " + totalInLevel;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isCollected && other.CompareTag("Player"))
        {
            isCollected = true;
            TimeRecordScript.collectiblesInCurrentRun++;

            if (secretsTMP != null)
            {
                secretsTMP.text = "Secrets: " + TimeRecordScript.collectiblesInCurrentRun + " / " + totalInLevel;
            }

            if (sfxSource != null && pickupSound != null)
            {
                sfxSource.PlayOneShot(pickupSound);
            }

            Destroy(gameObject);
        }
    }
}

