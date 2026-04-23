using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class BoundedEntity : MonoBehaviour
{
    protected Rigidbody2D m_Rigidbody2D;
    protected Collider2D m_Collider2D;
    protected SpriteRenderer m_SpriteRenderer;

    [SerializeField]
    protected Rect m_bounds;

    [SerializeField]
    protected int m_health = 3;

    [SerializeField]
    protected int m_maxHealth = 5;

    void Awake()
    {
        m_Rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        m_SpriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        m_Collider2D = gameObject.GetComponent<Collider2D>();
        Debug.Log("On Awake!");
    }

    protected virtual void LateUpdate()
    {
        if (!m_bounds.Contains(transform.position))
        {
            Vector2 newPosition = transform.position;

            if (transform.position.x < m_bounds.xMin)
            {
                newPosition.x = m_bounds.xMax;
            }
            else if (transform.position.x > m_bounds.xMax)
            {
                newPosition.x = m_bounds.xMin;
            }

            if (transform.position.y < m_bounds.yMin)
            {
                newPosition.y = m_bounds.yMax;
            }
            else if (transform.position.y > m_bounds.yMax)
            {
                newPosition.y = m_bounds.yMin;
            }

            transform.position = newPosition;
        }
    }

    protected virtual void OnEnable()
    {
        ResetHealth();
    }

    protected void ResetHealth()
    {
        m_health = m_maxHealth;
    }

    protected void LoseHealth()
    {
        m_health -= 1;
        if (m_health <= 0)
        {
            OnDie();
        }
    }
    protected void SpawnVFX(GameObject vfxPrefab)
    {
        if (vfxPrefab != null)
        {
            GameObject vfx = Instantiate(vfxPrefab, transform.position, Quaternion.identity);
           vfx.transform.position = transform.position; // Ensure the VFX is at the same position as the entity
        }
    }

    protected virtual void OnDie() { }
}
