using UnityEngine;
using System.Collections.Generic;

public class TileSpawner : MonoBehaviour
{
    [Header("Procedural Runway Configurations")]
    public GameObject[] tilePrefabs;       // Array slot: Drag your segment variants here
    public int initialTilesToSpawn = 5;
    public float tileLength = 30f;          // Length of a single tile prefab along the Z axis

    [Header("Platform Jump Constraints")]
    public float gapDistance = 4.0f;       // Fixed distance between tiles to allow jumping

    [Header("Progression Shifting Materials")]
    public Material phase1Material;        // Normal stage environment color
    public Material phase2Material;        // High-speed level progression color
    public int progressionThreshold = 300; // Score requirement to trigger theme change

    private List<GameObject> activeTiles = new List<GameObject>();

    private void Start()
    {
        // 1. Explicitly build the initial continuous chain using a direct local index multiplier
        for (int i = 0; i < initialTilesToSpawn; i++)
        {
            // Initial tiles spawn back-to-back using a fixed mathematical offset from the origin
            float initialZ = i * (tileLength + gapDistance);
            SpawnTileAtPosition(initialZ);
        }
    }

    private void Update()
    {
        // Stop environmental movements completely if the player has crashed
        if (GameManager.instance != null && !GameManager.instance.isAlive) return;

        float speed = 6f;
        if (GameManager.instance != null) speed = GameManager.instance.gameSpeed;

        // 2. Translate every track segment backward along the negative Z axis
        for (int i = activeTiles.Count - 1; i >= 0; i--)
        {
            GameObject tile = activeTiles[i];
            tile.transform.Translate(Vector3.back * speed * Time.deltaTime);

            // Recycling Trigger: If the track segment rolls completely behind the player's view space
            if (tile.transform.position.z <= -tileLength)
            {
                activeTiles.RemoveAt(i);
                Destroy(tile);
                
                // Calculate exactly where the physical edge of the track is right now
                float furthestZ = GetFurthestTileZPosition();
                
                // Snap the new segment perfectly at the true physical endpoint anchor
                SpawnTileAtPosition(furthestZ + tileLength + gapDistance);
            }
        }
    }

    private void SpawnTileAtPosition(float zPosition)
    {
        if (tilePrefabs.Length == 0) return;

        // Pick a random track segment configuration layout variant
        int randomPrefabIndex = Random.Range(0, tilePrefabs.Length);
        
        // Spawn it natively at the explicit vector coordinate
        GameObject newTile = Instantiate(tilePrefabs[randomPrefabIndex], new Vector3(0f, 0f, zPosition), Quaternion.identity);
        
        ApplyProgressionMaterial(newTile);
        activeTiles.Add(newTile);
    }

    private float GetFurthestTileZPosition()
    {
        // Fallback reference point if the list array encounters an edge-case empty state
        if (activeTiles.Count == 0) return 0f;

        float highestZ = activeTiles[0].transform.position.z;
        
        // Loop through remaining active blocks to identify the physical tail-end container location
        foreach (GameObject tile in activeTiles)
        {
            if (tile.transform.position.z > highestZ)
            {
                highestZ = tile.transform.position.z;
            }
        }
        
        return highestZ;
    }

    private void ApplyProgressionMaterial(GameObject tile)
    {
        if (GameManager.instance == null) return;

        MeshRenderer meshRenderer = tile.GetComponent<MeshRenderer>();
        if (meshRenderer == null) return;

        if (GameManager.instance.score >= progressionThreshold)
        {
            if (phase2Material != null) meshRenderer.material = phase2Material;
        }
        else
        {
            if (phase1Material != null) meshRenderer.material = phase1Material;
        }
    }
}