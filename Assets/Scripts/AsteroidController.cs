using System;
using Unity.VisualScripting;
using UnityEngine;

public class AsteroidController : BoundedEntity
{
    [SerializeField]
    private int m_size;

    [SerializeField]
    private float m_forcePower;

    [SerializeField]
    private float m_constantPower;
    public int Size => m_size;

    [SerializeField]
    private float m_angularPower;

    public event Action<AsteroidController> OnAsteroidDestroyed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_Rigidbody2D.AddForce(
            UnityEngine.Random.insideUnitCircle * m_Rigidbody2D.mass * m_forcePower,
            ForceMode2D.Impulse
        );
        m_Rigidbody2D.angularVelocity = UnityEngine.Random.Range(-m_angularPower, m_angularPower);
    }

    private void FixedUpdate()
    {
        Vector3 direction = transform.up;
        m_Rigidbody2D.AddForce(
            (direction * m_Rigidbody2D.mass * m_constantPower) * Time.fixedDeltaTime,
            ForceMode2D.Impulse
        );
       
    }

    // Update is called once per frame
    void Update() { }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            LoseHealth();
        }
    }

    protected override void OnDie()
    {
        OnAsteroidDestroyed?.Invoke(this);
    }
}
