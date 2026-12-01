using UnityEngine;

public class EnemyPool : MonoBehaviour
{
    public static EnemyPool Instance { get; private set; }

    private readonly System.Collections.Generic.Dictionary<GameObject, System.Collections.Generic.List<GameObject>> pools =
        new System.Collections.Generic.Dictionary<GameObject, System.Collections.Generic.List<GameObject>>();

    void Awake()
    {
        Instance = this;
    }

    public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (!pools.TryGetValue(prefab, out var list))
        {
            list = new System.Collections.Generic.List<GameObject>();
            pools[prefab] = list;
        }

        GameObject enemy = null;
        for (int i = list.Count - 1; i >= 0; i--)
        {
            if (!list[i].activeInHierarchy)
            {
                enemy = list[i];
                list.RemoveAt(i);
                break;
            }
        }

        if (enemy == null)
            enemy = Instantiate(prefab);

        enemy.transform.position = position;
        enemy.transform.rotation = rotation;
        enemy.SetActive(true);
        list.Add(enemy);
        return enemy;
    }

    public void ReturnToPool(GameObject enemy)
    {
        enemy.SetActive(false);
    }
}
