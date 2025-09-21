using UnityEngine;

[CreateAssetMenu(fileName ="NPCStats", menuName = "NPC/NPCStats")]
public class NPCStats : ScriptableObject
{
    [SerializeField] private Vector3 _spawnPosition;
    [SerializeField] private Vector3[] _partolPositions;

    public Vector3 SpawnPosition { get { return _spawnPosition; }}
    public Vector3[] PartolPositions { get { return _partolPositions; }}
}
