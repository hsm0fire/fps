using UnityEngine;

public class Enemy : MonoBehaviour
{
    WaveManager waveManager;

    private void Start()
    {
        waveManager = gameObject.GetComponent<WaveManager>();
    }

    
}