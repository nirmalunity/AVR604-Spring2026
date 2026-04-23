using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.VFX;

public class ShipController : BoundedEntity
{
    private float m_turnInput;

    private float m_forwardInput;

    [SerializeField]
    float m_turnSpeed = 10f;

    [SerializeField]
    float m_forwardSpeed = 5f;

    [SerializeField]
    private float m_maxspeed = 10f;

    [SerializeField]
    private float m_maxBoostSpeed = 10f;

    [SerializeField]
    private float m_BoostSpeed = 30f;

    [SerializeField]
    private float m_stoppingPower = 10f;

    [SerializeField]
    private GameObject m_bulletPrefab;

    [SerializeField]
    private GameObject m_deathVFXPrefab;

    [SerializeField]
    private float m_fireDelay = 0.5f;

    [SerializeField]
    private float m_fireCount = 0f;

    [SerializeField]
    private bool m_isFiring;

    [SerializeField]
    private bool m_isBoosting;

    [SerializeField]
    private AnimationCurve m_fullscreenEase;

    [Header("Sound Effects ")]
    [SerializeField]
    private SoundEffectHandler m_fireSoundFX;

    [SerializeField]
    private SoundEffectHandler m_deathSoundFX;

    [SerializeField]
    private SoundEffectHandler m_hitSoundFX;

    [SerializeField]
    private Material m_fullScreenEffectMaterial;

    [SerializeField]
    private GameObject m_shield;

    [SerializeField]
    private bool m_isDead;
    private float m_nextFireTime;

    private bool m_isInvulnerable;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_nextFireTime = 0f;

        Debug.Log("On Start!");
    }

    // Update is called once per frame

    void OnMove(InputValue value)
    {
        Vector2 moveInputDirection = value.Get<Vector2>();
        Debug.Log("moveInputDirection: " + moveInputDirection);
        m_turnInput = moveInputDirection.x;
        m_forwardInput = moveInputDirection.y;
    }

    void OnAttack(InputValue value)
    {
        m_isFiring = value.Get<float>() > 0f;
        Debug.Log("On Attack!");
    }

    void OnBoost(InputValue value)
    {
        m_isBoosting = value.Get<float>() > 0f;
        Debug.Log("On Boost!");
    }

    public int targetFrameRate = 60;

    protected override void LateUpdate()
    {
        Application.targetFrameRate = targetFrameRate;
        if (m_isDead)
        {
            return;
        }
        m_Rigidbody2D.rotation -= (m_turnInput * m_turnSpeed) * Time.deltaTime * 100f;

        if (m_isBoosting)
        {
            m_Rigidbody2D.AddRelativeForce(Vector2.up * ((m_BoostSpeed * 100f)) * Time.deltaTime);
        }

        if (m_forwardInput > 0)
        {
            m_Rigidbody2D.AddRelativeForce(
                (m_forwardInput * (m_forwardSpeed * 100f)) * Time.deltaTime * Vector2.up
            );
        }
        else if (m_forwardInput < 0)
        {
            m_Rigidbody2D.linearVelocity = Vector2.Lerp(
                m_Rigidbody2D.linearVelocity,
                Vector2.zero,
                m_stoppingPower * Time.deltaTime
            );
        }
        if (m_isBoosting && m_Rigidbody2D.linearVelocity.magnitude > m_maxBoostSpeed)
        {
            m_Rigidbody2D.linearVelocity =
                m_Rigidbody2D.linearVelocity.normalized * m_maxBoostSpeed;
        }
        else if (!m_isBoosting && m_Rigidbody2D.linearVelocity.magnitude > m_maxspeed)
        {
            m_Rigidbody2D.linearVelocity = m_Rigidbody2D.linearVelocity.normalized * m_maxspeed;
        }

        if (m_Rigidbody2D.linearVelocity.magnitude > m_maxspeed)
        {
            m_Rigidbody2D.linearVelocity = m_Rigidbody2D.linearVelocity.normalized * m_maxspeed;
        }

        base.LateUpdate();
        if (m_isFiring)
        {
            TrySpawnBullet();
        }
        else
        {
            m_fireCount = m_fireDelay;
        }
    }

    void TrySpawnBullet()
    {
        if (m_fireCount > m_fireDelay)
        {
            m_fireCount = 0f;
            GameObject bullet = Instantiate(m_bulletPrefab, transform.position, transform.rotation);
            bullet.transform.position = transform.position + transform.up * 3f; // Adjust the offset as needed
            bullet.transform.up = transform.up; // Set the bullet's direction to match the ship's facing direction
            m_isFiring = false; // Reset firing state to prevent continuous firing

            if (m_fireSoundFX != null)
            {
                m_fireSoundFX.Play();
            }
        }
        else
        {
            m_fireCount += Time.deltaTime;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (m_isInvulnerable)
        {
            return; // Ignore collisions while invulnerable
        }
        if (collision.gameObject.CompareTag("Asteroid"))
        {
            m_hitSoundFX?.Play();
            LoseHealth();
            StartCoroutine(HitRoutine());
        }
    }

    protected override void OnDie()
    {
        Debug.Log("Ship Destroyed!");
        GameEvents.Instance.PlayerDeath();

        SpawnVFX(m_deathVFXPrefab);

        m_deathSoundFX?.Play();

        m_isDead = true;

        m_SpriteRenderer.enabled = false; // Hide the ship's sprite
        m_Collider2D.enabled = false; // Disable the ship's collider to prevent further collisions
        m_Rigidbody2D.simulated = false; // Stop the ship's physics simulation

        StartCoroutine(RespawnPlayer()); // Start the respawn process
    }

    IEnumerator RespawnPlayer()
    {
        yield return new WaitForSeconds(1f); // Wait for 3 seconds before respawning

        m_Rigidbody2D.position = Vector2.zero; // Reset the ship's position to the center of the screen

        m_Rigidbody2D.linearVelocity = Vector2.zero; // Reset the ship's velocity
        m_Rigidbody2D.transform.position = Vector2.zero; // Ensure the ship's position is reset
        m_Rigidbody2D.rotation = 0f; // Reset the ship's rotation

        m_SpriteRenderer.enabled = true; // Show the ship's sprite

        ResetHealth();
        m_shield.SetActive(true); // Reactivate the shield if it was deactivated on death
        m_Rigidbody2D.simulated = true; // Re-enable the ship's physics simulation
        m_Collider2D.enabled = true; // Re-enable the ship's collider
        m_isDead = false; // Reset the death state
        m_isInvulnerable = true; // Reset invulnerability state after respawn

        yield return new WaitForSeconds(3f); // Optional: Add a short delay before re-enabling the ship

        m_shield.SetActive(false); // Deactivate the shield after respawn if you want it to be temporary
        m_isInvulnerable = false; // End invulnerability after the respawn delay
    }

    private IEnumerator HitRoutine()
    {
        float amount = 0f;
        while (amount < 1f)
        {
            yield return new WaitForSeconds(0.15f / 100);
            amount += 0.01f;
            m_fullScreenEffectMaterial.SetFloat("_Amount", m_fullscreenEase.Evaluate(amount));
        }

        while (amount > 0f)
        {
            yield return new WaitForSeconds(0.15f / 100);
            amount -= 0.01f;
            m_fullScreenEffectMaterial.SetFloat("_Amount", m_fullscreenEase.Evaluate(amount));
        }
    }

    private void OnEnable()
    {
        Debug.Log("On Enable!");
    }

    private void OnDisable()
    {
        Debug.Log("On Disable!");
    }
}

public class EnemyShipController : ShipController
{
    private void OnEnable()
    {
        Debug.Log("Enemy Ship Enabled!");
    }

    private void OnDisable()
    {
        Debug.Log("Enemy Ship Disabled!");
    }
}
