using System.Collections.Generic;
using UnityEngine;
using Unity.AI.Navigation;
using UnityEngine.AI;

public class DungeonPart : MonoBehaviour
{
    [SerializeField]
    private LayerMask roomsLM;

    [SerializeField]
    private GameObject barricade; //prevents player for doors that go nowhere 

    public List<Transform> entries;
    //public new Collider collider; //checks overlapping rooms (new = hide an accessible member)
    public Collider[] colliders;

    [SerializeField]
    private float barricadeOffset = 2f;

    public bool HasAvailableEntry(out Transform entrypoint)
    {
        if (entries == null || entries.Count == 0)
        {
            entrypoint = null;
            return false;
        }

        Transform entryResult = null;
        bool result = false;

        int totalRetry = 100;
        int retryIndex = 0;

        if (entries.Count == 1)
        {
            Transform entry = entries[0];
            if (entry.TryGetComponent<EntryPoint>(out EntryPoint res))
            {
                if (res.IsOccupied())
                {
                    result = false;
                    entryResult = null;
                }
                else
                {
                    result = true;
                    entryResult = entry;
                    res.SetOccupied();
                }
                entrypoint = entryResult;
                return result;
            }
        }

        while (entryResult == null && retryIndex < totalRetry) //no infinite retries
        {
            int randEntryIndex = Random.Range(0, entries.Count);
            Transform entry = entries[randEntryIndex];

            if (entry.TryGetComponent<EntryPoint>(out EntryPoint entryPoint))
            {
                if (!entryPoint.IsOccupied())
                {
                    entryResult = entry;
                    result = true;
                    entryPoint.SetOccupied();
                    break;
                }
            }
            retryIndex++;
        }

        entrypoint = entryResult;
        return result;
    }

    public void UnusedEntry(Transform entrypoint)
    {
        if (entrypoint.TryGetComponent<EntryPoint>(out EntryPoint entry))
        {
            entry.SetOccupied(false);
        }
    }

    public void FillEmptyDoors()
    {
        entries.ForEach((entry) =>
        {
            if (entry.TryGetComponent(out EntryPoint entryPoint))
            {
                if (!entryPoint.IsOccupied())
                {
                    GameObject wall = Instantiate(barricade);
                    //?wall.GetComponent<NetworkObject>().Spawn(true);
                    wall.transform.position = entry.transform.position + (Vector3.up * barricadeOffset);
                    wall.transform.rotation = entry.transform.rotation;
                    wall.transform.SetParent(transform); // so it belongs to the room
                }
            }
        });
    }

    public void EnableEnemies()
    {
        // Get every Transform in this room, including inactive children.
        Transform[] children = GetComponentsInChildren<Transform>(true);

        foreach (Transform child in children)
        {
            if (child.CompareTag("Enemy"))
            {
                ScoreManager.Instance.AddEnemy();
                child.gameObject.SetActive(true);
            }
        }
    }

    public void InitializeNavMesh()
    {
        NavMeshSurface[] surfaces =
            GetComponentsInChildren<NavMeshSurface>(true);

        foreach (NavMeshSurface surface in surfaces)
        {
            if (surface.navMeshData == null)
            {
                Debug.LogWarning(
                    "No NavMeshData assigned to: " + surface.name
                );

                continue;
            }

            surface.AddData();
        }
    }
}
