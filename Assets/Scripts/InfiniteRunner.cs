using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class InfiniteRunner : MonoBehaviour
{
    public GameObject player;                // Reference to the player object
    public GameObject platformPrefab;       // Platform prefab to spawn
    public GameObject obstaclePrefab;
    public GameObject decorationPrefab1;
    public GameObject decorationPrefab2;
    public GameObject decorationPrefab3;
    public GameObject decorationPrefab4;
    public GameObject decorationPrefab5;
    public GameObject decorationPrefab6;
    public GameObject decorationPrefab7;
    public GameObject decorationPrefab8;
    public GameObject lavaPrefab;
    public GameObject pillarPrefab2;
    public GameObject pillarPrefab3;
    public GameObject pillarPrefab4;
    public float platformLength = 10f;      // Length of a single platform
    public int numPlatforms = 5;            // Number of platforms to spawn ahead
    public float platformWidth = 5f;        // Width of the platform
    public float playerSpeed = 10f;         // Forward speed of the player
    public float sidewaysSpeed = 5f;        // Sideways movement speed
    public float laneWidth = 2.5f;          // Distance between lanes
    public int numLanes = 3;                // Total number of lanes (e.g., 3 for left, center, right)
    public GameObject coinPrefab;
    public float obstacleSpawnDelay = 5f;
    private float spawnZ = 0f;              // Position to spawn the next platform
    private Queue<GameObject> activePlatforms = new Queue<GameObject>();
    private int currentLane = 1;            // Current lane index (0 = left, 1 = center, 2 = right)
    private bool canSpawnObstacles = false;
    public float spawnOffset = 2f;
    void Start()
    {

        Invoke(nameof(EnableObstacleSpawning), obstacleSpawnDelay);
        // Spawn initial platforms
        for (int i = 0; i < numPlatforms; i++)
        {
            SpawnPlatform();
        }
    }
    void EnableObstacleSpawning()
    {
        // Enable obstacle spawning after the delay
        canSpawnObstacles = true;
    }
    public void ChangeScene()
    {
        SceneManager.LoadScene(0);
    }
    void Update()
    {
        if (player.GetComponent<Player>().isDead != true)
        {
            // Forward movement
            player.transform.Translate(Vector3.forward * playerSpeed * Time.deltaTime);

            // Sideways movement
            HandleSidewaysMovement();

            // Check if the player has passed the first platform
            if (player.transform.position.z - platformLength > activePlatforms.Peek().transform.position.z)
            {
                RecyclePlatform();
            }
        }
    }

    void HandleSidewaysMovement()
    {
        // Detect input for changing lanes
        if (Input.GetKeyDown(KeyCode.A) && currentLane > 0)
        {

            currentLane--; // Move left
        }
        else if (Input.GetKeyDown(KeyCode.D) && currentLane < numLanes - 1)
        {

            currentLane++; // Move right
        }

        // Calculate the target X position based on the current lane
        float targetX = (currentLane - (numLanes / 2)) * laneWidth;

        // Smoothly move the player towards the target X position
        Vector3 targetPosition = new Vector3(targetX, player.transform.position.y, player.transform.position.z);
        player.transform.position = Vector3.MoveTowards(player.transform.position, targetPosition, sidewaysSpeed * Time.deltaTime);
    }

    void SpawnPlatform()
    {
        // Spawn a new platform at the spawn position
        GameObject platform = Instantiate(platformPrefab, new Vector3(0, 0, spawnZ), Quaternion.identity);
        activePlatforms.Enqueue(platform);
        if (canSpawnObstacles)
        {
            SpawnObstacles(platform);
        }
        SpawnPillars(platform);

        SpawnCoins(platform);
        spawnZ += platformLength;
    }

    void SpawnObstacles(GameObject platform)
    {
        int numObstacles = Random.Range(1, numLanes); // Random number of obstacles per platform

        for (int i = 0; i < numObstacles; i++)
        {
            // Randomly select a lane for the obstacle
            int lane = Random.Range(0, numLanes);
            float obstacleX = (lane - (numLanes / 2)) * laneWidth;

            // Randomize the position along the platform's length
            float obstacleZ = Random.Range(-platformLength / 2, platformLength / 2);

            // Instantiate the obstacle
            Vector3 obstaclePosition = new Vector3(obstacleX, 0f, platform.transform.position.z + obstacleZ);
            Instantiate(obstaclePrefab, obstaclePosition, obstaclePrefab.transform.rotation, platform.transform);


        }

    }
    void SpawnPillars(GameObject platform)
    {
        // Calculate lava positions
        Vector3 leftLavaPosition = new Vector3(-platformWidth, 0, platform.transform.position.z);
        Vector3 rightLavaPosition = new Vector3(platformWidth, 0, platform.transform.position.z);

        GameObject[] prefabs = { lavaPrefab, pillarPrefab2, pillarPrefab3, pillarPrefab4 };
        GameObject prefabToSpawn = prefabs[Random.Range(0, prefabs.Length)];
        // Instantiate lava planes on both sides of the platform
        Instantiate(prefabToSpawn, leftLavaPosition, prefabToSpawn.transform.rotation, platform.transform);
        Instantiate(prefabToSpawn, rightLavaPosition, prefabToSpawn.transform.rotation, platform.transform);

        // Spawn objects between the pillars
        // SpawnObjectsBetweenPillars(platform, leftLavaPosition, rightLavaPosition);
    }
    void SpawnObjectsBetweenPillars(GameObject platform, Vector3 leftPillarPosition, Vector3 rightPillarPosition)
    {
        List<float> placedZPositions = new List<float>(); // Track Z positions of placed prefabs

        int numberOfObjects = Random.Range(1, 3); // Adjust number of objects
        float minSpacing = 2.5f; // Minimum spacing between objects

        for (int i = 0; i < numberOfObjects; i++)
        {
            // Determine which pillar the object will align with
            bool isLeftPillar = Random.value > 0.5f;

            // Use the fixed X position of the respective pillar
            float objectX = isLeftPillar ? leftPillarPosition.x : rightPillarPosition.x;

            // Randomize Z position relative to the platform's length
            float objectZ = Random.Range(
                platform.transform.position.z - platformLength / 2 + 1f,
                platform.transform.position.z + platformLength / 2 - 1f
            );

            // Ensure no overlap with previously placed Z positions
            bool overlaps = placedZPositions.Exists(z => Mathf.Abs(z - objectZ) < minSpacing);
            if (!overlaps)
            {
                // Determine spawn position
                Vector3 spawnPosition = new Vector3(objectX, 0f, objectZ);

                // Randomly choose a prefab to spawn
                GameObject prefabToSpawn = GetRandomPrefab();
                Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity, platform.transform);

                // Track the Z position
                placedZPositions.Add(objectZ);
            }
        }
    }

    // Returns a random prefab to spawn
    GameObject GetRandomPrefab()
    {
        // Replace with your actual list of prefabs
        GameObject[] prefabs = { decorationPrefab1, decorationPrefab2, decorationPrefab3, decorationPrefab4, decorationPrefab5, decorationPrefab6, decorationPrefab7, decorationPrefab8 };
        return prefabs[Random.Range(0, prefabs.Length)];
    }

    private int nextCoinLane = 0; // Start with the left lane

    void SpawnCoins(GameObject platform)
    {
        // Calculate the X position for the current lane
        float coinX = (nextCoinLane - (numLanes / 2)) * laneWidth;

        // Spawn coins in a line along the platform
        int numCoins = 5; // Number of coins to spawn in a row
        float spacing = platformLength / (numCoins + 1); // Spacing between coins

        for (int i = 0; i < numCoins; i++)
        {
            // Calculate the Z position for each coin
            float coinZ = platform.transform.position.z - platformLength / 2 + spacing * (i + 1);

            // Instantiate the coin
            Vector3 coinPosition = new Vector3(coinX, 1f, coinZ); // Coins float slightly above the platform
            Instantiate(coinPrefab, coinPosition, Quaternion.identity, platform.transform);
        }

        // Update the lane for the next platform
        nextCoinLane = (nextCoinLane + 1) % numLanes; // Cycle through lanes (0, 1, 2)
    }
    void RecyclePlatform()
    {
        // Recycle the first platform
        GameObject oldPlatform = activePlatforms.Dequeue();
        Destroy(oldPlatform);

        // Spawn a new platform at the end
        SpawnPlatform();
    }

    public void Quitgame()
    {
        Application.Quit();
    }

}