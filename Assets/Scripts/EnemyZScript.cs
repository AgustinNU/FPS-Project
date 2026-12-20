using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class EnemyZScript : MonoBehaviour
{
    public TextMeshProUGUI healthText;
    public Image healthBar;
    public int health = 100;
    private float maxHealth;
    public Animator enemyAnimator;
    public CapsuleCollider  collider;
    public Canvas canvas;
    public NavMeshAgent navMesh;
    private bool isDead = false;
    public GameControllerScript gameController;
    public Transform player;
    public float attackRange = 4f;
    public float attackCooldown = 2f;
    private float nextAttackTime = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        maxHealth = health;
        enemyAnimator = GetComponentInChildren<Animator>();
        collider = GetComponent<CapsuleCollider>();
        canvas = GetComponentInChildren<Canvas>();
        navMesh = GetComponent<NavMeshAgent>();
        gameController = FindAnyObjectByType<GameControllerScript>();
        player = GameObject.FindGameObjectWithTag("Player").transform;

    }
   

    // Update is called once per frame
    void Update()
    {
        if (isDead || player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackRange && Time.time >= nextAttackTime)
    {
        enemyAnimator.SetTrigger("Attack");
        nextAttackTime = Time.time + attackCooldown;
    }
}

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Projectile"))
        {
            Destroy(collision.gameObject);
            health -= 25;
            healthText.text = health.ToString();
            healthBar.fillAmount = health / maxHealth;
            enemyAnimator.SetTrigger("onHit");

            if (isDead)
            {  
                return;
            }

            if (health <= 0)
            {
                isDead = true;
                gameObject.tag = "Untagged";
                enemyAnimator.ResetTrigger("onHit");
                enemyAnimator.ResetTrigger("Attack");
                navMesh.isStopped = true;
                canvas.enabled = false;

                foreach (Collider col in GetComponentsInChildren<Collider>())
                {
                    col.enabled = false;
                }

                enemyAnimator.SetTrigger("Die");
                gameController.EnemyEliminated();
                DropItemScript dropSystem = GetComponent<DropItemScript>();

                if (dropSystem != null)
                {
                    dropSystem.DropItem();
                }

                Destroy(gameObject, 4f);
            }
        }
    }

}
