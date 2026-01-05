using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float attackRange = 1.2f;

    [Header("Attack")]
    [SerializeField] private float timeToKill = 5f;
    [SerializeField] private float stunDuration = 2f;
    [SerializeField] private float pushBackForce = 2f;

    private NavMeshAgent agent;
    private Transform player;
    private PlayerController playerScript;
    
    private bool isLatched = false;
    private bool isStunned = false;
    private float killTimer = 0f;
    private float stunTimer = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        playerScript = player.GetComponent<PlayerController>();
    }

    void Update()
    {
        if (isStunned)
        {
            stunTimer -= Time.deltaTime;
            if (stunTimer <= 0) 
            {
                isStunned = false;
                agent.enabled = true; // Wake up
            }
            return;
        }

        if (isLatched)
        {
            HandleLatchLogic();
            return;
        }

        // --- Normal Chase ---
        float dist = Vector3.Distance(transform.position, player.position);
        
        if (dist <= attackRange && !playerScript.IsLatched())
        {
            LatchOntoPlayer();
        }
        else if (dist <= detectionRange)
        {
            if (agent.enabled) agent.SetDestination(player.position);
        }
    }

    void LatchOntoPlayer()
    {
        isLatched = true;
        killTimer = timeToKill;
        agent.enabled = false; // Stop moving
        
        // Attach to player visually (Backpack style)
        transform.SetParent(player);
        transform.localPosition = new Vector3(0, 1.2f, -0.6f); 
        transform.localRotation = Quaternion.identity;

        playerScript.LatchEnemy();
    }

void HandleLatchLogic()
    {
        // 1. Check if player shook us off
        if (!playerScript.IsLatched()) 
        {
            Detach();
            return;
        }

        // 2. Count down to death
        killTimer -= Time.deltaTime;
        if (killTimer <= 0)
        {
            // --- FIX IS HERE: Detach FIRST, then Respawn ---
            Detach(true); // Get off the player!
            playerScript.Respawn(); // NOW teleport the player
        }
    }

    void Detach(bool silent = false)
    {
        isLatched = false;
        transform.SetParent(null); // Unparent
        
        if (!silent)
        {
            // Push back slightly
            Vector3 pushDir = (transform.position - player.position).normalized;
            pushDir.y = 0;
            transform.position += pushDir * pushBackForce;
            
            // Stun
            isStunned = true;
            stunTimer = stunDuration;
        }
        else
        {
             agent.enabled = true; // Reset immediately if player died
        }
    }
}