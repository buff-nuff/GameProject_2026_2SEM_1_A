using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 30;
    [SerializeField] private int currentHealth;

    [SerializeField] private GameObject dropItemPrefabs;
    [SerializeField] private Vector3 dropOffset = new Vector3(0f, 0.5f, 0f);
    private bool isDead;

    [SerializeField] private float deathDuration = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        Debug.Log(name + "남은 체력" + currentHealth);

        if (currentHealth <= 0)
        {
            StartCoroutine(Die());
        }
        else
        {
            EnemyAI enemyAI = GetComponent<EnemyAI>();
            if (enemyAI != null) enemyAI.ReactToHit();
        }
    }
    private IEnumerator Die()
    {
        isDead = true;

        EnemyAI enemyAI = GetComponent<EnemyAI>();

        if (enemyAI != null && enemyAI.StopforDeath())
        {
            yield return new WaitForSeconds(deathDuration);
        }

        if (dropItemPrefabs != null)
        {
            Instantiate(dropItemPrefabs, transform.position + dropOffset, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
