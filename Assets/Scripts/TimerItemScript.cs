using UnityEngine;

public class TimerItemcript : MonoBehaviour
{
    [Header("Item Config")]
    public float timeModifier = 10f;

    [Header("Visual Animation")]
    public float rotationSpeed = 90f;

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
            Destroy(gameObject);
        }
    }
}
