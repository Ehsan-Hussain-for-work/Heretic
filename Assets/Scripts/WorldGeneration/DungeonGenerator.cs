using System.Collections.Generic;
using System.Reflection.Metadata;
using Unity.VisualScripting;
using UnityEngine;

public class DungeonGenerator : MonoBehaviour
{
    public static DungeonGenerator Instance { get; private set; }

    [SerializeField]
    private GameObject entrance; //1st spot where rooms will branch from

    [SerializeField]
    private List<GameObject> rooms; //rooms that can spawn

    [SerializeField]
    private GameObject finalRoom; //rooms with unique probabilities (boss rooms probably)

    [SerializeField]
    private int RoomNum = 10; //total num of rooms

    [SerializeField]
    private LayerMask roomsLM; //almost like a tag

    private List<DungeonPart> genRooms; //all rooms generated from the algorithm

    private bool isGen = false; //checks if room is generated or not

    private void Start()
    {
        Instance = this;
        genRooms = new List<DungeonPart>();

        // Generate and position all rooms.
        Gen();

        // Fill all unused doorways.
        foreach (DungeonPart room in genRooms)
        {
            room.FillEmptyDoors();
        }

        // Register each room's NavMesh.
        foreach (DungeonPart room in genRooms)
        {
            room.InitializeNavMesh();
        }

        // Enable enemies.
        foreach (DungeonPart room in genRooms)
        {
            room.EnableEnemies();
        }

        // Start enemy tracking.
        ScoreManager.Instance.TrackEnemies();

        // Mark generation as complete.
        isGen = true;
    }

    private void Gen()
    {
        for (int i = 0; i <= RoomNum; i++)
        {
            if (genRooms.Count < 1)
            {
                GameObject genRoom = Instantiate(
                    entrance, //where all rooms will start from
                    transform.position,
                    transform.rotation
                );
                //Debug.Log("Starting room instantiated: " + genRoom.name);

                if (genRoom.TryGetComponent<DungeonPart>(out DungeonPart dungeonPart))
                {
                    genRooms.Add(dungeonPart);
                }
                //Debug.Log("Room added to generation list: " + dungeonPart.name);

            }
            else
            {
                DungeonPart randGenRoom = null;
                Transform room1Entry = null;
                int totalRetry = 100;
                int retryIndex = 0;

                //In cases where Random lasts too long
                while (randGenRoom == null && retryIndex < totalRetry)
                {
                    int randLinkIndex = Random.Range(0, genRooms.Count);
                    DungeonPart testRoom = genRooms[randLinkIndex];

                    if (testRoom.HasAvailableEntry(out room1Entry))
                    {
                        randGenRoom = testRoom;
                        break;
                    }
                    retryIndex++;
                }

                if (randGenRoom == null || room1Entry == null)
                {
                    Debug.LogWarning("No available room entry points.");
                    break;
                }

                // GameObject alignedDoor = Instantiate(door, transform.position, transform.rotation);

                GameObject newGenRoom;

                // if (specialRooms.Count > 0)
                // {

                // }

                int randIndex = Random.Range(0, rooms.Count);
                newGenRoom = Instantiate(
                    rooms[randIndex],
                    transform.position,
                    transform.rotation
                );

                if (newGenRoom.TryGetComponent<DungeonPart>(out DungeonPart dungeonPart))
                {
                    if (dungeonPart.HasAvailableEntry(out Transform room2Entry))
                    {
                        AlignRooms(
                            newGenRoom.transform,
                            room1Entry,
                            room2Entry
                        );
                        //Debug.Log("Room alignment completed.");

                        if (CheckIntersection(dungeonPart))
                        {
                            dungeonPart.UnusedEntry(room2Entry);
                            randGenRoom.UnusedEntry(room1Entry);
                            RetryPlacement(newGenRoom);
                            continue;
                        }

                        // counts successfully positioned rooms.
                        genRooms.Add(dungeonPart);
                    }
                    else
                    {
                        // Release the previously reserved doorway.
                        randGenRoom.UnusedEntry(room1Entry);

                        Destroy(newGenRoom);
                    }
                }
            }
        }

        GenerateFinalRoom();
    }

    private void GenerateFinalRoom()
    {
        if (finalRoom == null)
        {
            Debug.LogWarning("No final room assigned!");
            return;
        }

        DungeonPart randGenRoom = null;
        Transform room1Entry = null;

        int totalRetry = 100;
        int retryIndex = 0;

        // Find an existing room with an available doorway.
        while (randGenRoom == null && retryIndex < totalRetry)
        {
            int randLinkIndex = Random.Range(0, genRooms.Count);

            DungeonPart testRoom = genRooms[randLinkIndex];

            if (testRoom.HasAvailableEntry(out room1Entry))
            {
                randGenRoom = testRoom;
                break;
            }

            retryIndex++;
        }

        if (randGenRoom == null || room1Entry == null)
        {
            Debug.LogWarning("Could not find an available doorway for the final room.");
            return;
        }

        // Instantiate the final room.
        GameObject newGenRoom = Instantiate(
            finalRoom,
            transform.position,
            transform.rotation
        );

        if (newGenRoom.TryGetComponent<DungeonPart>(out DungeonPart dungeonPart))
        {
            if (dungeonPart.HasAvailableEntry(out Transform room2Entry))
            {
                // Align the final room with the selected doorway.
                AlignRooms(
                    newGenRoom.transform,
                    room1Entry,
                    room2Entry
                );

                // Check whether the final room intersects another room.
                if (CheckIntersection(dungeonPart))
                {
                    dungeonPart.UnusedEntry(room2Entry);
                    randGenRoom.UnusedEntry(room1Entry);

                    RetryPlacement(newGenRoom);
                    return;
                }

                // Successfully positioned.
                genRooms.Add(dungeonPart);

                Debug.Log("Final room successfully generated: " + newGenRoom.name);
            }
            else
            {
                randGenRoom.UnusedEntry(room1Entry);

                Destroy(newGenRoom);

                Debug.LogWarning("Final room has no available entry points.");
            }
        }
        else
        {
            randGenRoom.UnusedEntry(room1Entry);
            Destroy(newGenRoom);

            Debug.LogWarning("Final room does not have a DungeonPart component.");
        }
    }

    private void AlignRooms(Transform room2, Transform room1Entry, Transform room2Entry)
    {
        //forward = Z axes facing outward
        float angle = Vector3.SignedAngle(
            room2Entry.forward,
            -room1Entry.forward,
            Vector3.up
        );

        room2.Rotate(Vector3.up, angle);

        //calcs the diff between room1 & room2
        Vector3 offset = room1Entry.position - room2Entry.position;

        room2.position += offset; //moves room2 to be next to room1

        //everything teleports into place aligned, even from rounding values
        Physics.SyncTransforms();
    }

    private bool CheckIntersection(DungeonPart dungeonPart)
    {
        bool didIntersect = false;
        foreach (Collider collider in dungeonPart.colliders)
        {

            Collider[] hits = Physics.OverlapBox(
                collider.bounds.center,
                collider.bounds.extents, //*collider.bounds.size / 2, //apparently OverlapBox() doubles this
                Quaternion.identity, roomsLM //apparently this isn't taking rotations into count
            );

            foreach (Collider hit in hits)
            {
                //bool didHitDungeonPart = false;

                //if (hit == collider) //room hits itself
                if (hit.transform.IsChildOf(dungeonPart.transform))
                {
                    continue; //"we don't care" response
                }

                if (hit != collider) //room hits something else
                {
                    didIntersect = true;
                    break;
                }
            }
        }

        return didIntersect;
    }

    //might need a better safety feature
    private void RetryPlacement(GameObject item)
    {
        if (!item.TryGetComponent<DungeonPart>(out DungeonPart dungeonPart))
        {
            Destroy(item);
            return;
        }

        int totalRetry = 100;
        for (int i = 0; i < totalRetry; i++)
        {
            DungeonPart randGenRoom = null;
            Transform room1Entry = null;

            // Find an existing room with an available entry.
            int randLinkIndex = Random.Range(0, genRooms.Count);

            DungeonPart testRoom = genRooms[randLinkIndex];

            if (testRoom.HasAvailableEntry(out room1Entry))
            {
                randGenRoom = testRoom;
            }

            if (randGenRoom == null || room1Entry == null)
            {
                continue;
            }

            // Find an available entry in the new room.
            if (!dungeonPart.HasAvailableEntry(out Transform room2Entry))
            {
                randGenRoom.UnusedEntry(room1Entry);
                break;
            }

            // Align the rooms.
            AlignRooms(
                item.transform,
                room1Entry,
                room2Entry
            );

            // Check for intersections.
            if (CheckIntersection(dungeonPart))
            {
                // Release both reserved entries.
                dungeonPart.UnusedEntry(room2Entry);
                randGenRoom.UnusedEntry(room1Entry);

                continue;
            }

            // Placement successful.
            if (!genRooms.Contains(dungeonPart))
            {
                genRooms.Add(dungeonPart);
            }

            return;
        }

        Debug.LogWarning("Could not successfully place room: " + item.name);

        Destroy(item);
    }
}
