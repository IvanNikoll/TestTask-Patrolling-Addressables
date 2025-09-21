using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class NPCSpawner : MonoBehaviour
{
    [SerializeField] private AssetReference _enemyPrefab;
    [SerializeField] private Vector3 _spawnPosition;
    [SerializeField] private Vector3[] _partolPositions;
    [SerializeField] NPCStats _stats;
    private bool _isSpawned;

    private void Start()
    {
        _spawnPosition = _stats.SpawnPosition;
        _partolPositions = _stats.PartolPositions;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!_isSpawned)
        {
            _isSpawned = true;
            other.TryGetComponent<PlayerController>(out PlayerController playerController);
            if (playerController != null)
                SpawnNPC();
        }
    }

    private async void SpawnNPC()
    {
        AsyncOperationHandle <GameObject> handle = _enemyPrefab.LoadAssetAsync<GameObject>();
        await handle.Task;
        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            GameObject enemy = handle.Result;
            InstantiateEnemy(enemy);
            Addressables.Release(handle);
        }
        else throw new ArgumentNullException();
    }

    private void InstantiateEnemy(GameObject enemy)
    {
        GameObject spawnedNPC = Instantiate(enemy, _spawnPosition, Quaternion.identity);
        NPCController controller = spawnedNPC.GetComponent<NPCController>();
        if (controller != null)
            controller.InitializeNPC(_partolPositions);
    }
}
