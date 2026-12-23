using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class BossCombat : MonoBehaviour
{
    [Header("Attack 1")]
    [SerializeField] private int attack1Damage = 15;
    [SerializeField]
    private float attack1Radius = 0.75f,
        attack1Offset = 0.8f, attack1YHeight = 0.9f,
        attack1WindupDuration = 0.15f;
    [SerializeField]
    private bool attack1IsUnstoppable = false,
        attack1IsVisible = false;
    [SerializeField] private float attack1Cooldown = 1.5f;
    private float attack1Next;

    [Header("Attack 2")]
    [SerializeField] private int attack2Damage = 10;
    [SerializeField]
    private float attack2Radius = 2f,
        attack2Offset = 0f, attack2YHeight = 0.9f,
        attack2WindupDuration = 0.45f;
    [SerializeField]
    private bool attack2IsUnstoppable = true,
        attack2IsVisible = false;
    [SerializeField] private float attack2Cooldown = 4f;
    private float attack2Next;

    [Header("Attack 3")]
    [SerializeField] private int attack3Damage = 40;
    [SerializeField]
    private float attack3Radius = 1.3f,
        attack3Offset = 1f, attack3YHeight = 0.9f,
        attack3WindupDuration = 0.8f;
    [SerializeField]
    private bool attack3IsUnstoppable = true,
        attack3IsVisible = true;
    [SerializeField]
    private float attack3LungeDistance = 1.5f,
    attack3LungeDuration = 0.3f,
    attack3JumpHeight = 0.8f;
    [SerializeField] private float attack3Cooldown = 9f;
    private float attack3Next;

    [Header("Components")]
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private SpriteRenderer attackVisual;
    [SerializeField] private Transform bossVisual;

    private Rigidbody2D rb;
    private Coroutine lungeCoroutine;
    private Vector3 originalVisualPosition;

    private Health playerHealth, enemyHealth;
    private Animator animator;
    private Vector2 attackDirection = Vector2.down;
    private Transform player;
    private bool isAttacking = false;

    private Coroutine windupCoroutine;

    private void Awake()
    {
        playerHealth = GameObject.FindGameObjectWithTag("Player")
            .GetComponent<Health>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        enemyHealth = GetComponent<Health>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        if (bossVisual != null)
            originalVisualPosition = bossVisual.localPosition;

        HideAttack();
    }

    private void Update()
    {
        animator.SetBool("canAttack1", Time.time >= attack1Next);
        animator.SetBool("canAttack2", Time.time >= attack2Next);
        animator.SetBool("canAttack3", Time.time >= attack3Next);

        if (isAttacking)
            return;
    }

    public void Attack1()
    {
        Attack(attack1Damage, attack1Radius, attack1Offset,
            attack1YHeight, attack1IsUnstoppable);
    }

    public void Attack2()
    {
        Attack(attack2Damage, attack2Radius, attack2Offset,
            attack2YHeight, attack2IsUnstoppable);
    }

    public void Attack3()
    {
        Attack(attack3Damage, attack3Radius, attack3Offset,
            attack3YHeight, attack3IsUnstoppable);
    }

    public void LungeAttack3()
    {
        if (lungeCoroutine != null)
            return;

        attackDirection = ((Vector2)player.position - rb.position).normalized;

        HideAttack();
        lungeCoroutine = StartCoroutine(Lunge());
    }

    private IEnumerator Lunge()
    {
        Vector2 startPosition = rb.position;
        Vector2 targetPosition = startPosition
            + attackDirection * attack3LungeDistance;

        float elapsedTime = 0f;

        while (elapsedTime < attack3LungeDuration)
        {
            yield return new WaitForFixedUpdate();

            elapsedTime += Time.fixedDeltaTime;

            float progress = Mathf.Clamp01(
                elapsedTime / attack3LungeDuration);

            // Move horizontally across the arena
            rb.MovePosition(Vector2.Lerp(
                startPosition, targetPosition, progress));

            // Simulate jumping into the air
            float height = Mathf.Sin(progress * Mathf.PI)
                * attack3JumpHeight;

            if (bossVisual != null)
            {
                bossVisual.localPosition = originalVisualPosition
                    + new Vector3(0, height, 0);
            }
        }

        if (bossVisual != null)
            bossVisual.localPosition = originalVisualPosition;

        lungeCoroutine = null;
    }

    public void PrepareAttack1()
    {
        attack1Next = Time.time + attack1Cooldown;

        PrepareAttack(attack1Radius, attack1Offset,
            attack1YHeight, attack1IsUnstoppable,
            attack1IsVisible, attack1WindupDuration);
    }

    public void PrepareAttack2()
    {
        attack2Next = Time.time + attack2Cooldown;

        PrepareAttack(attack2Radius, attack2Offset,
            attack2YHeight, attack2IsUnstoppable,
            attack2IsVisible, attack2WindupDuration);
    }

    public void PrepareAttack3()
    {
        attack3Next = Time.time + attack3Cooldown;

        PrepareAttack(attack3Radius, attack3Offset,
            attack3YHeight, attack3IsUnstoppable,
            attack3IsVisible, attack3WindupDuration);
    }

    private void PrepareAttack(float radius, float offset,
        float yHeight, bool isUnstoppable, bool isVisible,
        float windupDuration)
    {
        attackDirection = ((Vector2)player.position - rb.position).normalized;
        isAttacking = true;

        if (isVisible)
            ShowAttack(radius, offset, yHeight);
        else
            HideAttack();

        CancelWindup();

        if (windupDuration > 0f)
            windupCoroutine = StartCoroutine(Windup(windupDuration));
    }

    private IEnumerator Windup(float windupDuration)
    {
        animator.speed = 0f;

        yield return new WaitForSeconds(windupDuration);

        animator.speed = 1f;
        windupCoroutine = null;
    }

    private void CancelWindup()
    {
        if (windupCoroutine != null)
        {
            StopCoroutine(windupCoroutine);
            windupCoroutine = null;
        }

        animator.speed = 1f;
    }

    private void Attack(int damage, float radius, float offset,
        float yHeight, bool isUnstoppable)
    {
        HideAttack();

        if (enemyHealth.isHurting && !isUnstoppable)
            return;

        Collider2D player = GetPlayer(radius, offset, yHeight);

        if (player != null && playerHealth != null)
        {
            SoundManager.PlaySound(SoundType.METALSOUND, 0.5f);
            playerHealth.TakeDamage(damage);
        }
        else
            SoundManager.PlaySound(SoundType.AXE, 0.5f);
    }

    private Collider2D GetPlayer(float radius, float offset,
        float yHeight)
    {
        return Physics2D.OverlapCircle(
            getAttackPoint(offset, yHeight),
            radius,
            playerLayer);
    }

    private Vector2 getAttackPoint(float offset, float yHeight)
    {
        return (Vector2)transform.position
            + (offset * attackDirection)
            + new Vector2(0, yHeight);
    }

    private void ShowAttack(float radius, float offset,
        float yHeight)
    {
        attackVisual.enabled = true;

        Vector2 attackPoint = getAttackPoint(offset, yHeight);

        attackVisual.transform.position = new Vector3(
            attackPoint.x,
            attackPoint.y,
            0);

        float newScale = (radius * 2)
            / attackVisual.transform.parent.lossyScale.x;

        attackVisual.transform.localScale =
            new Vector3(newScale, newScale, 1);
    }

    public void HideAttack()
    {
        attackVisual.enabled = false;
    }

    public void EndAttack()
    {
        CancelWindup();
        HideAttack();

        if (lungeCoroutine != null)
        {
            StopCoroutine(lungeCoroutine);
            lungeCoroutine = null;
        }

        if (bossVisual != null)
            bossVisual.localPosition = originalVisualPosition;

        isAttacking = false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            getAttackPoint(attack3Offset, attack3YHeight),
            attack3Radius);
    }
}