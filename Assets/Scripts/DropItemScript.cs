using UnityEditor.SceneManagement;
using UnityEngine;

public class DropItemScript : MonoBehaviour
{
    [Header("Items Prefabs")]
    public GameObject clockPrefab;
    public GameObject bombPrefab;
    //public GameObject healthPrefab;

    [Header("Drop Configuration")]
    [Range(0f, 100f)] public float clockDropChance = 25f;
    [Range(0f, 100f)] public float bombDropChance = 45f;
    //[Range(0f, 100f)] public float healthDropChance = 15f;

    [Header("Drop Position Configuration")]
    public float heightAboveGround = -0.5f;

    public void DropItem()
    {
        float randomValue = Random.Range(0f, 100f);
        GameObject itemToSpawn = null;

        if (randomValue <= clockDropChance)
        {
            itemToSpawn = clockPrefab;
        }
        else if (randomValue <= clockDropChance + bombDropChance)
        {
            itemToSpawn = bombPrefab;
        }
        //else if (randomValue <= clockDropChance + bombDropChance + healthDropChance)
        //{
        //    ItemToSpawn = healthPrefab;
        //}

        if (itemToSpawn != null)
        {
            Vector3 spawnPos = transform.position;

            if (Physics.Raycast(transform.position + Vector3.up, Vector3.down, out RaycastHit hit, 5f))
            {
                spawnPos = hit.point + Vector3.up * heightAboveGround;
            }

            Instantiate(itemToSpawn, spawnPos, Quaternion.identity);
        }
    }
}
