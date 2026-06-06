using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public float MaxSpawnTime = 1;
    public float Timer = 0; // Burada değişken adın "Timer"
    public float SpawnHeight;
    public GameObject Pipe;

    void Start()
    {
        GameObject NewPipe = Instantiate(Pipe);
        NewPipe.transform.position = transform.position + new Vector3(0, Random.Range(-SpawnHeight, SpawnHeight), 0);
    }

    void Update()
    {
        if (Timer > MaxSpawnTime)
        {
            GameObject NewPipe = Instantiate(Pipe);
            NewPipe.transform.position = transform.position + new Vector3(0, Random.Range(-SpawnHeight, SpawnHeight), 0);

            Destroy(NewPipe, 10f);
            Timer = 0;
        }

        // DÜZELTME: Ekran görüntüsünde burası "Time" kalmış olabilir. 
        // Yukarıda "Timer" dediğin için burası da "Timer" olmalı.
        Timer += Time.deltaTime;
    }
}