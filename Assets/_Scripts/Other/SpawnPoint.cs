using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;

    void Start() => GameManager.Instance.InstantiatePlayer(spawnPoint);
}
