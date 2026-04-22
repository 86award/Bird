using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ObstaclePooling : MonoBehaviour
{
    [SerializeField] private Obstacle _obstaclePrefab;

    [SerializeField] private Transform _spawnPosition;

    [SerializeField] private float _spawnTime = 0f;

    [SerializeField] private float _spawnInterval = 3f;

    [SerializeField] private float _highestSpawnY = 3f;
    [SerializeField] private float _lowestSpawnY = -3f;

    private IObjectPool<Obstacle> objectPool;

    [SerializeField] private int _defaultCapacity = 10;

    [SerializeField] private int _maxSize = 20;

    private void Awake()
    {
        objectPool = new ObjectPool<Obstacle>(CreateObstacle, OnGetFromPool, OnReleaseToPool,
            OnDestroyPooledObject, true, _defaultCapacity, _maxSize);
    }

    private Obstacle CreateObstacle()
    {
        Obstacle obstacleInstance = Instantiate(_obstaclePrefab);
        obstacleInstance.ObjectPool = objectPool; // setting the field of the instance
        return obstacleInstance;
    }
    private void OnGetFromPool(Obstacle pooledObstacle)
    {
        pooledObstacle.gameObject.SetActive(true);
    }

    private void OnReleaseToPool(Obstacle pooledObstacle)
    {
        pooledObstacle.gameObject.SetActive(false);
    }

    private void OnDestroyPooledObject(Obstacle pooledObstacle)
    {
        Destroy(pooledObstacle.gameObject);
    }

    private void FixedUpdate()
    {
        if (Time.time > _spawnTime)
        {
            Obstacle obstacle = objectPool.Get(); // retrieve object from pool
            if (obstacle == null) return;

            // create a random height position
            float randomHeight = UnityEngine.Random.Range(_lowestSpawnY, _highestSpawnY); // adjust range as needed
            Vector3 spawnPos = _spawnPosition.position + new Vector3(0, randomHeight, 0);

            obstacle.transform.SetPositionAndRotation(spawnPos, _spawnPosition.rotation);
            _spawnTime = Time.time + _spawnInterval;
        }
    }
}