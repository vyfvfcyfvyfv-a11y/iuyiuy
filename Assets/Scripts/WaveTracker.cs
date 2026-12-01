using UnityEngine;

public class WaveTracker : MonoBehaviour
{
    public WaveSpawner spawner;

    void OnDisable()
    {
        if (spawner != null)
            spawner.NotifyEnemyDeath();
    }
}
