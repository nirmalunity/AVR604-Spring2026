using UnityEngine;

public class CollectibleController : MonoBehaviour
{
    [SerializeField]
    private int m_pickupScore;


public void OnTriggerEnter2D(Collider2D collision)
    {
       if(collision.TryGetComponent<ShipController>(out ShipController ship))
        {
            GameEvents.Instance.AddToScore(m_pickupScore);
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() { }

    // Update is called once per frame
    void Update() { }
}
