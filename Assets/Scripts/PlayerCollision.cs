using UnityEngine;
using System.Collections;

public class PlayerCollision : MonoBehaviour
{
    [Header("Interaction Filter Layers")]
    public LayerMask obstacleLayer;
    public LayerMask coinLayer;

    [Header("Game Juice Particle Prefabs")]
    public GameObject coinSparklePrefab;   
    public GameObject crashBlastPrefab;    

    private void OnTriggerEnter(Collider other)
    {
        // Guard Clause: If the game loop or player is already marked dead, drop execution immediately
        if (GameManager.instance != null && !GameManager.instance.isAlive) return;

        // 1. Hazard Impact Collision
        if (((1 << other.gameObject.layer) & obstacleLayer) != 0)
        {
            Debug.Log("Studio Sendai Collision Matrix Triggered!");

            // Spawn and forcefully fire the crash explosion particle system
            if (crashBlastPrefab != null)
            {
                GameObject blastInstance = Instantiate(crashBlastPrefab, transform.position, Quaternion.identity);
                ParticleSystem ps = blastInstance.GetComponent<ParticleSystem>();
                if (ps != null) ps.Play();
            }
            
            if (AudioManager.instance != null && AudioManager.instance.obstacleCrashSFX != null)
            {
                AudioManager.instance.PlaySFX(AudioManager.instance.obstacleCrashSFX);
            }

            // Tell the local controller to freeze and drop gravity pulls before transitioning scenes
            PlayerController controller = GetComponent<PlayerController>();
            if (controller != null)
            {
                controller.FreezeOnCrash();
            }

            // Stop game loop and hide player instead of crashing scene instantly
            StartCoroutine(HandleCrashSequence());
        }
        
        // 2. Coin Pickup Collection
        else if (((1 << other.gameObject.layer) & coinLayer) != 0)
        {
            Debug.Log("Studio Sendai Coin Item Collected!");

            if (coinSparklePrefab != null)
            {
                GameObject sparkleInstance = Instantiate(coinSparklePrefab, other.transform.position, Quaternion.identity);
                ParticleSystem ps = sparkleInstance.GetComponent<ParticleSystem>();
                if (ps != null) ps.Play();
                
                Destroy(sparkleInstance, 1.0f); // Auto-recycle clone out of memory
            }

            if (AudioManager.instance != null && AudioManager.instance.coinPickupSFX != null)
            {
                AudioManager.instance.PlaySFX(AudioManager.instance.coinPickupSFX);
            }

            if (GameManager.instance != null) GameManager.instance.AddScore(10);
            other.gameObject.SetActive(false);
        }
    }

    private IEnumerator HandleCrashSequence()
    {
        if (GameManager.instance != null) GameManager.instance.gameSpeed = 0f; // Stop track scrolling
        
        // Disable visuals so character appears destroyed by the blast cloud
        MeshRenderer mr = GetComponent<MeshRenderer>();
        if (mr != null) mr.enabled = false;
        
        // Wait exactly 1.0 second on screen to allow particles to burst beautifully
        yield return new WaitForSeconds(1.0f);

        // Load Game Over Scene container
        if (GameManager.instance != null) GameManager.instance.PlayerDied();
    }
}