using UnityEngine;
using System.Collections;

public class EnemyAI : MonoBehaviour
{
    //대상 감지
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private float dectectRange = 6.0f;

    //정지 거리와 속도
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float moveSpeed = 2.0f;

    //공격 관련된 변수

    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float windUpTime = 0;
    [SerializeField] private float attackRecovery = 0.4f;
    [SerializeField] private float attackCoolDown = 1.0f;

    bool isAttacking = false;

    [SerializeField] private Animator animator;
    private string currentMotion;

    [SerializeField] private float hitDuration = 0.35f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isAttacking) return;

        if (playerHealth == null && playerHealth.IsDead())
        {
            PlayMotion("Idle01");
            return;
        }


        Vector3 offset = OffsetToPlayer();
        float distance = offset.magnitude;

        if (distance > dectectRange)
        {
            PlayMotion("Idle01");
            return;
        }


        if (distance > 0.01f) transform.rotation = Quaternion.LookRotation(offset);

        if (distance <= attackRange + 0.01f)
        {
            PlayMotion("Run01");

            Vector3 stopPoint = transform.position + offset.normalized * (distance - attackRange);
            transform.position = Vector3.MoveTowards(transform.position, stopPoint, moveSpeed * Time.deltaTime);
            
        }
        else
        {
            StartCoroutine(Attack());

        }

        transform.rotation = Quaternion.LookRotation(offset);


        

    }

    private Vector3 OffsetToPlayer()
    {
        Vector3 Offset = playerHealth.transform.position - transform.position;
        Offset.y = 0;
        return Offset;
    }

    private IEnumerator Attack()
    {
        isAttacking = true;

        PlayMotion("Attack02", true);

        Debug.Log("적 공격 준비 ", this);
        yield return new WaitForSeconds(windUpTime);

        if (playerHealth != null && !playerHealth.IsDead() && OffsetToPlayer().magnitude <= attackRange + 0.01f)
        {
            playerHealth.TakeDamage(attackDamage);
            Debug.Log("적 공격 명중 ", this);
        }
        else
        {
            Debug.Log("적 공격 빗나감 ", this);
        }

        yield return new WaitForSeconds(attackRecovery);
        PlayMotion("Idle01", true);
        yield return new WaitForSeconds(attackCoolDown);

        isAttacking = false;
    }

    private bool PlayMotion(string motion, bool restart = false)
    {
        if (animator == null || animator.runtimeAnimatorController == null) return false;

        int state = Animator.StringToHash("Base Layer." + motion);
        if (!animator.HasState(0, state)) return false;
        if (currentMotion == motion && !restart) return true;

        animator.CrossFadeInFixedTime(state, 0.1f, 0, 0f);
        currentMotion = motion;
        return true;
    }

    public void ReactToHit()
    {
        if (!PlayMotion("GetHit01", true)) return;

        StopAllCoroutines();
        StartCoroutine(HoldHitPose());
    }

    private IEnumerator HoldHitPose()
    {
        isAttacking = true;
        yield return new WaitForSeconds(hitDuration);
        isAttacking = false;
    }

    public bool StopforDeath()
    {
        StopAllCoroutines();
        enabled = false;
        return PlayMotion("Death01");
    }
}
