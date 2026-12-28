using System.Collections;
using UnityEngine;

public class ResourceManager : ObjectManager<Resource>
{
    private Coroutine _respawnRoutine;

    private void OnEnable()
    {
        _respawnRoutine = StartCoroutine(Respawn());
    }

    private void OnDisable()
    {
        StopRespawn();
    }

    private IEnumerator Respawn()
    {
        while (true)
        {
            yield return null;

            if (Spawner.ActiveObjectCount > 0)
            {
                continue;
            }

            SpawnToTarget();
            yield return null; 
        }
    }

    private void StopRespawn()
    {
        if (_respawnRoutine != null)
        {
            StopCoroutine(_respawnRoutine);
            _respawnRoutine = null;
        }
    }

}
