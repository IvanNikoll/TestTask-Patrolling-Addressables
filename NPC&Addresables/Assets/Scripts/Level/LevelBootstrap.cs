using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class LevelBootstrap : MonoBehaviour
{
    [SerializeField] private AssetReference _terrainPrefab;
    [SerializeField] private AssetReference _playerPrefab;
    [SerializeField] private AssetReference _audioSourcePrefab;
    [SerializeField] private Transform _terrainSpawnPosition;
    [SerializeField] private Transform _playerSpawnPosition;
    

    private void Start()
    {
        Spawn(_terrainPrefab,_terrainSpawnPosition);
        Spawn(_playerPrefab,_playerSpawnPosition);
        Spawn(_audioSourcePrefab, _terrainSpawnPosition);
    }

    private async void Spawn(AssetReference reference, Transform transform)
    {
        AsyncOperationHandle <GameObject> handle = reference.InstantiateAsync(transform.position, transform.rotation);
        await handle.Task;
        if (handle.Status != AsyncOperationStatus.Succeeded)
        {
            throw new ArgumentNullException();
        }
    }
}
