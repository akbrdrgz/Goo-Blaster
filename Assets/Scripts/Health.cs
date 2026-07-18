using Unity.VisualScripting;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] int maxHealth = 100;
    [SerializeField] int currentHealth;
    [SerializeField] ParticleSystem hitParticles;
    [SerializeField] bool applyCameraShake; // NEW
    [SerializeField] bool isPlayer;
    GameObject scoreUIText;
    CameraShake cameraShake; // NEW

    public GameManager gameManager; //reference to game managegr


    void Awake()
    {
        currentHealth = maxHealth;
    }

    // ---- NEW - START ----
    void Start()
    {
        cameraShake = Camera.main.GetComponent<CameraShake>();
        scoreUIText = GameObject.Find("TextScore");
    }
    // ---- NEW - END ----

    void OnTriggerEnter2D(Collider2D other)
    {
        DamageDealer damageDealer = other.GetComponent<DamageDealer>();

        if (damageDealer != null)
        {
            TakeDamage(damageDealer.GetDamage());
            PlayHitParticles();
            damageDealer.Hit();
            //scoreUIText.GetComponent<GameScore>().Score += 100;

            // ---- NEW - START ----
            if (applyCameraShake)
            {
                cameraShake.Play();
            }
            // ---- NEW - END ----
        }
    }

    void TakeDamage(int damage)
    {
        if (currentHealth <= 0) { return; } // Prevent taking damage if already dead
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            if (isPlayer)
            {
                gameManager.SetGameState(GameManager.GameState.GameOver);
                gameObject.SetActive(false);
            } else {
                    scoreUIText.GetComponent<GameScore>().Score += 100;
                    Destroy(gameObject);
                }
        }
    }

    public void resetHealth()
    {
        currentHealth = maxHealth;
    }

    void PlayHitParticles()
    {
        if (hitParticles != null)
        {
            ParticleSystem particles = Instantiate(hitParticles, transform.position, Quaternion.identity);
            Destroy(particles.gameObject, particles.main.duration + particles.main.startLifetime.constantMax);
        }
    }
}