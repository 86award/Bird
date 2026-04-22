using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(Rigidbody2D))]
public class Obstacle : MonoBehaviour
{

    [SerializeField] private float _hSpeed;

    private IObjectPool<Obstacle> objectPool;

    // public property to give the projectile a reference to its ObjectPool
    public IObjectPool<Obstacle> ObjectPool { get { return objectPool; } set => objectPool = value; }

    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        _rb.linearVelocityX = _hSpeed;
    }
}
