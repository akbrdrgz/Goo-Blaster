using UnityEngine;
using System.Collections;

public class Shooter : MonoBehaviour
{
    [Header("Base Variables")] // NEW - Organizes Inspector
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] float projectileSpeed = 10f;
    [SerializeField] float projectileLifetime = 5f;
    [SerializeField] float baseFireRate = 0.2f; // CHANGED - Renamed from fireRate

    [Header("AI Variables")] // NEW - AI section
    [SerializeField] bool useAI; // NEW - Enable AI auto-firing
    [SerializeField] float fireRateVariance = 0f; // NEW - Randomization
    [SerializeField] float minimumFireRate = 0.2f; // NEW - Safety minimum

    [HideInInspector] public bool isFiring; // CHANGED - Hidden for AI enemies
    Coroutine fireCoroutine;
    [SerializeField] Transform projectileSpawnPoint; // assign in inspector


    void Start() // NEW - Auto-enable AI firing
    {
        if (useAI)
        {
            isFiring = true;
        }
    }

    void Update()
    {
        Fire();
    }

    void Fire()
    {
        if (isFiring && fireCoroutine == null)
        {
            fireCoroutine = StartCoroutine(FireContinuously());
        }
        else if (!isFiring && fireCoroutine != null)
        {
            StopCoroutine(fireCoroutine);
            fireCoroutine = null;
        }
    }

    IEnumerator FireContinuously()
    {
        while (true)
        {
            GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);

            projectile.transform.rotation = transform.rotation; // NEW - Match shooter rotation

            Rigidbody2D projectileRB = projectile.GetComponent<Rigidbody2D>();
            projectileRB.linearVelocity = transform.up * projectileSpeed;

            Destroy(projectile, projectileLifetime);


            float waitTime = Random.Range(baseFireRate - fireRateVariance, baseFireRate + fireRateVariance);
            waitTime = Mathf.Clamp(waitTime, minimumFireRate, float.MaxValue);

            yield return new WaitForSeconds(waitTime); // NEW - Randomized fire rate
        }
    }
}
