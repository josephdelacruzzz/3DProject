using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// The hound's behaviour: patrol, chase, search and attack
public class MonsterMovement : MonoBehaviour {
    [Header("Movement")]
    [SerializeField] private float patrolSpeed = 2.5f;
    [SerializeField] private float chaseSpeed = 4.5f;

    [Header("Detection")]
    [SerializeField] private float detectionDistance = 16f;
    [SerializeField] private float loseDistance = 20f;

    [Header("Attack")]
    [SerializeField] private float attackDistance = 2f;
    [SerializeField] private float attackCooldown = 1.5f;

    [Header("Patrol")]
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float pointStopDistance = 1f;

    [Header("Attack Reaction")]
    [SerializeField] private float attackHitDelay = .7f;

    [Header("Search")]
    [SerializeField] private float searchDuration = 6f;

    [Header("Audio")]
    [SerializeField] private float patrolFootstepInterval = 0.55f;
    [SerializeField] private float chaseFootstepInterval = 0.35f;

    private float footstepTimer;

    private NavMeshAgent agent;
    private Animator animator;
    private Transform player;

    private int currentPatrolPoint;
    private bool chasing;
    private bool searching;
    private bool hasCaughtPlayer;
    private bool attackInProgress;

    private float searchTimer;
    private float nextAttackTime;
    private Vector3 lastKnownPlayerPosition;

    // Cache the navigation agent and animator
    private void Awake(){
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
    }

    // Find the player and begin patrolling
    private void Start(){
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null){
            player = playerObject.transform;
        } else {
            Debug.LogError("Monster could not find an object tagged Player.");
            return;
        }

        if (!agent.isOnNavMesh) {
            Debug.LogError("The Hound is not standing on the NavMesh.");
            return;
        }
        agent.speed = patrolSpeed;
        MoveToNextPatrolPoint();
    }

    // Pick what the hound should do based on distance to the player
    private void Update(){
        if (!agent.isOnNavMesh || player == null){
            return;
        }
        float distanceToPlayer = Vector3.Distance(transform.position,player.position);

        if (!chasing && !searching && distanceToPlayer <= detectionDistance){
            StartChasing();
        } else if (chasing && distanceToPlayer > loseDistance) {
            BeginSearching();
        }

        if (chasing) {
            ChasePlayer(distanceToPlayer);
        } else if (searching) {
            SearchForPlayer();
        } else {
            Patrol();
        }

        HandleFootsteps();

        if (animator != null)
            animator.SetFloat( "Speed", agent.velocity.magnitude);
        
    }

    // Walk to the next patrol point after reaching the current one
    private void Patrol() {
        if (patrolPoints == null || patrolPoints.Length == 0)
            return;

        if (!agent.pathPending && agent.remainingDistance <= pointStopDistance) {
            currentPatrolPoint = (currentPatrolPoint + 1) % patrolPoints.Length;
            MoveToNextPatrolPoint();
        }
    }

    // Head towards the current patrol point
    private void MoveToNextPatrolPoint() {
        if (patrolPoints == null || patrolPoints.Length == 0 ||!agent.isOnNavMesh)
            return;

        agent.isStopped = false;
        agent.speed = patrolSpeed;
        agent.SetDestination( patrolPoints[currentPatrolPoint].position);
    }

    // Switch to chase speed and play the chase sound
    private void StartChasing(){
        searching = false;
        chasing = true;
        agent.isStopped = false;
        agent.speed = chaseSpeed;
        if (Audio.Instance != null)
            Audio.Instance.PlayHoundChase(transform);

        Debug.Log("Hound started chasing the player.");
    }

    // Follow the player, and attack when close enough
    private void ChasePlayer(float distanceToPlayer) {
        lastKnownPlayerPosition = player.position;
        if (distanceToPlayer <= attackDistance) {
            agent.isStopped = true;
            agent.ResetPath();
            FacePlayerForAttack();
            TryAttack();
            return;
        }

        agent.isStopped = false;
        agent.SetDestination(player.position);

        if (distanceToPlayer > attackDistance + 1f)
            hasCaughtPlayer = false;
    }

    // Turn to face the player before biting
    private void FacePlayerForAttack() {
        Vector3 directionToPlayer = player.position - transform.position;

        directionToPlayer.y = 0f;
        if (directionToPlayer.sqrMagnitude < 0.001f)
            return;

        transform.rotation = Quaternion.LookRotation( directionToPlayer.normalized, Vector3.up);
    }

    // Start a bite if the cooldown has passed
    private void TryAttack() {
        if (hasCaughtPlayer ||attackInProgress ||Time.time < nextAttackTime)
            return;

        attackInProgress = true;
        hasCaughtPlayer = true;
        nextAttackTime = Time.time + attackCooldown;

        agent.isStopped = true;
        agent.ResetPath();


        // if (UIManager.Instance != null) 
        //     UIManager.Instance.ShowBiteScreen();
        
        HoundAttack reaction = player.GetComponent<HoundAttack>();

        if (reaction != null)
            reaction.ReactToAttack(transform);

        if (animator != null)
            animator.SetTrigger("Attack");

        if (Audio.Instance != null)
            Audio.Instance.PlayBite();
                
        StartCoroutine(FinishAttack());
    }

    // Apply the bite after a short delay
    private IEnumerator FinishAttack() {
        yield return new WaitForSeconds(attackHitDelay);
        if (UIManager.Instance != null) 
            UIManager.Instance.ShowBiteScreen();

        if (GameManager.Instance != null)
            GameManager.Instance.PlayerCaught();

        attackInProgress = false;
    }

    // Lost the player: go to where they were last seen
    private void BeginSearching(){
        chasing = false;
        searching = true;
        searchTimer = searchDuration;
        hasCaughtPlayer = false;
        agent.isStopped = false;
        agent.speed = patrolSpeed;
        agent.SetDestination(lastKnownPlayerPosition);
        Debug.Log( "Hound is searching the player's last known position.");
    }

    // Search for a while, then return to patrol
    private void SearchForPlayer(){
        if (player == null)
            return;

        float distanceToPlayer = Vector3.Distance( transform.position, player.position);

        if (distanceToPlayer <= detectionDistance){
            StartChasing();
            return;
        }

        searchTimer -= Time.deltaTime;
        bool reachedLastKnownPosition = !agent.pathPending && agent.remainingDistance <= pointStopDistance;

        if (searchTimer <= 0f || reachedLastKnownPosition) {
            searching = false;
            MoveToNextPatrolPoint();
            Debug.Log( "Hound stopped searching and resumed patrol.");
        }
    }

    // Play hound footsteps, faster when chasing
    private void HandleFootsteps() {
        if (attackInProgress || agent.isStopped || agent.velocity.sqrMagnitude < 0.01f) {
            footstepTimer = 0f;
            return;
        }

        float interval = chasing ? chaseFootstepInterval : patrolFootstepInterval;
        footstepTimer += Time.deltaTime;

        if (footstepTimer < interval)
            return;

        footstepTimer = 0f;

        if (Audio.Instance != null) {
            Audio.Instance.PlayHoundFootstep(transform);
        }
    }
}