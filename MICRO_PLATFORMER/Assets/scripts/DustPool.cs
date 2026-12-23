
using System.Collections.Generic;
using UnityEngine;

public class DustPool : MonoBehaviour
{
    public static DustPool Instance;

    [SerializeField] GameObject dustPrefab;
    [SerializeField] int poolSize = 20;

    List<DustCloud> pool = new();

    void Awake()
    {
        Instance = this;

        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(dustPrefab, transform);

            obj.SetActive(false);

            pool.Add(obj.GetComponent<DustCloud>());
        }
    }

    // Original method: individual dust clouds
    public void Spawn(Vector3 position)
    {
        foreach (DustCloud cloud in pool)
        {
            if (!cloud.gameObject.activeSelf)
            {
                cloud.Spawn(position);
                return;
            }
        }
    }

    // New method: circular burst of dust clouds
    public void SpawnBurst(Vector3 position, int count = 6, float radius = 0.35f)
    {
        if (count <= 0)
            return;

        for (int i = 0; i < count; i++)
        {
            float angle = (360f / count) * i;
            float radians = angle * Mathf.Deg2Rad;

            Vector3 offset = new Vector3(
                Mathf.Cos(radians),
                0f,
                Mathf.Sin(radians)
            ) * radius;

            Spawn(position + offset);
        }
    }
}
