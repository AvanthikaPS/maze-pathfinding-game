using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GridPlayerMovement : MonoBehaviour
{
    [SerializeField] float trapStunDuration = 2f;
    bool isStunned = false;
    public int trapCount = 0;
    public int respawnCount = 0;
    StaminaSystem stamina;
    bool isInvulnerable = false;
    public float invulnerabilityDuration = 0.5f;
    Animator anim;

    public GameObject keyCollectEffect;
    public AudioClip keySound;
    public GameObject fireImpactEffect;
    public AudioClip hitSound;

    public float moveCooldown = 0.2f;
    public NodeType exitType = NodeType.Exit;
    PathComparisonManager pathComparisonManager;
    bool hasFinished = false;
    bool hasKey = false;
    Node lastCheckpoint = null;
    bool playerMoved = false;
    bool gameFinished = false;
    float idleTimer = 0f;
    float hintDelay = 3f;   // seconds before hint

    public int lives = 3;
    AStarPathfinder pathfinder;
    FogOfWarManager fogOfWarManager;
    GameUIManager ui;
    // public GameUIManager uiManager; // Add this line
    GridManager grid;
    Node startNode;
    Node currentNode;
    bool canMove = true;

    // ✅ THIS IS WHAT WAS MISSING
    public List<Node> playerPath = new List<Node>();

    void Start()
    {
        pathfinder = FindFirstObjectByType<AStarPathfinder>();
        grid = FindFirstObjectByType<GridManager>();
        pathComparisonManager = FindFirstObjectByType<PathComparisonManager>();
        ui = FindFirstObjectByType<GameUIManager>();
        stamina = GetComponent<StaminaSystem>();
        fogOfWarManager = FindFirstObjectByType<FogOfWarManager>();

        if (grid == null)
        {
            Debug.LogError("GridManager not found!");
            return;
        }

        currentNode = grid.NodeFromWorldPoint(transform.position);
        if (currentNode == null)
        {
            Debug.LogError("Start node is NULL!");
            return;
        }
        startNode = currentNode;   // save start position
        transform.position = currentNode.worldPosition;
        lastCheckpoint = null;
        playerPath.Add(currentNode);

        if (fogOfWarManager != null)
        {
            fogOfWarManager.Reveal(currentNode);
        }
        
        anim = GetComponent<Animator>();
        UpdateUIStats();
    }


    void Update()
    {
        if (gameFinished)
        return;

        // Manual hint
        if (GameModeManager.Instance != null &&
            !GameModeManager.Instance.IsHardcore() &&
            Input.GetKeyDown(KeyCode.H))
        {
            ShowHint();
        }


        if (!canMove || isStunned) return;


        int x = 0;
        int y = 0;

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            y = 1;
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            y = -1;

        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            x = -1;
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            x = 1;

        if (x != 0 || y != 0)
            TryMove(x, y);

        // 🧠 IDLE DETECTION (ADD THIS BLOCK)
        if (playerMoved)
        {
            idleTimer = 0f;
            playerMoved = false;
        }
        else
        {
            idleTimer += Time.deltaTime;

            if (idleTimer >= hintDelay)
            {
                if (GameModeManager.Instance != null &&
                    !GameModeManager.Instance.IsHardcore())
                {
                    ShowHint();
                }

                idleTimer = 0f;
            }
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            Respawn();
        }

        if (gameFinished)
        {
            HintHighlighter.Instance.Hide();
        }
        bool isMovingNow = (x != 0 || y != 0);

        if (anim != null)
        {
            anim.SetBool("isMoving", isMovingNow);
        }

    }

    void Die()
    {
        if (gameFinished) return;   // stop if already over
        lives--;
        UpdateUIStats();

        if (lives <= 0)
        {
            lives = 0;
            ui.ShowCinematicMessage("0 LIVES");

        #if !UNITY_WEBGL
            if (FirebaseManager.Instance != null && FirebaseManager.Instance.IsReady)
            {
                Debug.Log("🔥 Saving Hardcore Loss");

                FirestoreManager.Instance.SavePlayerData(
                    PlayerDataManager.playerName,
                    "Hardcore",
                    0,
                    0,
                    0
                );
            }
        #endif

            Invoke(nameof(ShowGameOverPanel), 1.5f);

            gameFinished = true;
            StopGame();
        }
        else
        {
            ui.ShowMessage("Life Lost! Lives remaining: " + lives);
            Respawn();
        }
    }

    void ShowGameOverPanel()
    {
        GameOverUI gameOverUI = FindFirstObjectByType<GameOverUI>();

        if (gameOverUI != null)
        {
            gameOverUI.ShowGameOver();
        }
        else
        {
            Debug.LogError("GameOverUI not found in scene!");
        }
    }

    void TryMove(int x, int y)
    {
        Debug.Log("TryMove called");

        int targetX = currentNode.gridX + x;
        int targetY = currentNode.gridY + y;

        Node targetNode = grid.GetNode(targetX, targetY);
        if (targetNode == null)
        {
            Debug.Log("NULL NODE at: " + targetX + "," + targetY);
            return;
        }
        if (targetNode != null &&
            targetNode.nodeType != NodeType.Wall &&
            (targetNode.nodeType != NodeType.Door || hasKey))

        {
            // --- STAMINA SHAKE IMPLEMENTATION ---
            // Only apply stamina in Hardcore mode
            if (GameModeManager.Instance != null &&
                GameModeManager.Instance.IsHardcore())
            {
                if (!stamina.CanMove())
                {
                    if (ui != null)
                    {
                        ui.ShakeStaminaBar();
                        ui.ShowMessage("Too exhausted to move!");
                    }
                    return;
                }

                stamina.Consume();
            }  // ✅ deduct stamina
            currentNode = targetNode;
            transform.position = currentNode.worldPosition;
            playerPath.Add(currentNode);
            ui.PopStepsIcon();
            UpdateUIStats();
            playerMoved = true;
            if (fogOfWarManager != null)
            {
                fogOfWarManager.Reveal(currentNode);
            }            
            Debug.Log("Current node type: " + currentNode.nodeType);

            if (currentNode.nodeType == NodeType.Key)
            {
                hasKey = true;

                // ✨ particle effect
                Instantiate(keyCollectEffect, currentNode.worldPosition, Quaternion.identity);

                ui.ShowMessage("Key collected!");

                if (keySound != null)
                    AudioSource.PlayClipAtPoint(keySound, transform.position);

                // 🔥 play disappear animation
                KeyDisappear keyAnim = currentNode.keyObject.GetComponent<KeyDisappear>();

                if (keyAnim != null)
                    keyAnim.Play();

                currentNode.nodeType = NodeType.Walkable;
            }

            if (currentNode.nodeType == NodeType.Door && hasKey)
            {
                ui.ShowMessage("Door unlocked!");

                Door door = currentNode.doorObject.GetComponent<Door>();
                if (door != null)
                    door.Open();

                currentNode.nodeType = NodeType.Walkable;
            }

            if (currentNode.nodeType == NodeType.Trap && !isStunned)
            {
                // Check if trap has TimedTrap script
                if (currentNode.timedTrap != null)
                {
                    if (currentNode.timedTrap.IsActive())
                    {
                        StartCoroutine(HandleTrap());
                    }
                    else
                    {
                        ui.ShowMessage("Trap inactive... safe!");
                    }
                }
                else
                {
                    // fallback if no timed script
                    StartCoroutine(HandleTrap());
                }
            }

            // Checkpoint
            if (currentNode.nodeType == NodeType.Checkpoint)
            {
                if (lastCheckpoint != currentNode) // only trigger once
                {
                    lastCheckpoint = currentNode;

                    ui.ShowMessage("Checkpoint reached!");
                    ActivateCheckpointVisual(currentNode);
                }
            }

            // Exit
            if (currentNode.nodeType == NodeType.Exit && !hasFinished)
            {
                GameObject glow = GameObject.Find("ExitGlow");
                if (glow != null)
                    glow.SetActive(true);

                hasFinished = true;
                gameFinished = true;

                // 🔥 Open chest FIRST
                ChestExit chest = GameObject.Find("Exit").GetComponent<ChestExit>();

                if (chest != null)
                {
                    chest.OpenChest();
                }

                // THEN stop game
                StopGame();

                pathComparisonManager.ComparePaths();
                stamina.canRegen = false;

                ui.ShowCinematicMessage("LEVEL COMPLETE");
            }

        }
    }

    void ActivateCheckpointVisual(Node node)
    {
        Collider2D col = Physics2D.OverlapPoint(node.worldPosition);

        if (col != null && col.gameObject.layer == LayerMask.NameToLayer("Checkpoint"))
        {
            GameObject flag = col.gameObject;

            // Color change
            SpriteRenderer sr = flag.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = new Color(0.5f, 1f, 0.5f);
            }

            // Animation trigger
            Animator anim = flag.GetComponent<Animator>();
            if (anim != null)
            {
                anim.SetTrigger("Activate");
            }

            // Sound
            AudioSource audio = flag.GetComponent<AudioSource>();
            if (audio != null)
            {
                audio.Play();
            }
        }
    }
    

    IEnumerator HandleTrap()
    {
        isStunned = true;
        canMove = false;
        trapCount++;
        UpdateUIStats();

        ui.ShowMessage("Trap triggered! Respawning...");

        yield return new WaitForSeconds(trapStunDuration);

        Respawn();

        canMove = true;
        isStunned = false;
        if (GameModeManager.Instance != null &&
            GameModeManager.Instance.IsHardcore())
        {
            Die();
            yield break;
        }

    }


    void ShowHint()
    {
        if (GameModeManager.Instance != null &&
            GameModeManager.Instance.IsHardcore())
            return;   // ❌ block in hardcore

        Node hintNode = pathfinder.GetNextHintNode(transform.position);

        if (hintNode != null)
        {
            ui.ShowMessage("Hint: Try moving here");
            HintHighlighter.Instance.Highlight(hintNode.worldPosition);
        }
        else
        {
            ui.ShowMessage("No path available!");
        }
    }

    void Respawn()
    {
        if (gameFinished)
            return;

        bool usedCheckpoint = lastCheckpoint != null;
        Node respawnNode = usedCheckpoint ? lastCheckpoint : startNode;

        currentNode = respawnNode;
        transform.position = currentNode.worldPosition;
        if (fogOfWarManager != null)
        {
            fogOfWarManager.Reveal(currentNode);
        }        
        respawnCount++;

        if (GameModeManager.Instance != null &&
            GameModeManager.Instance.IsHardcore())
        {
            playerPath.Clear();
            playerPath.Add(currentNode);
        }

        idleTimer = 0f;
        playerMoved = false;

        if (usedCheckpoint)
            ui.ShowMessage("Respawned at checkpoint");
        else
            ui.ShowMessage("Respawned at start");
    }
    
    System.Collections.IEnumerator MoveDelay()
    {
        canMove = false;
        yield return new WaitForSeconds(moveCooldown);
        canMove = true;
    }

    void UpdateUIStats()
    {
        if (ui == null)
        {
            Debug.Log("UI is NULL");
            return;
        }

        bool isHardcore = GameModeManager.Instance != null &&
                        GameModeManager.Instance.IsHardcore();

        string mode = isHardcore ? "Hardcore" : "AI Mode";

        int steps = playerPath.Count - 1;

        if (isHardcore)
        {
            ui.UpdateTopBar(mode, lives, trapCount, steps);
        }
        else
        {
            ui.UpdateTopBar(mode, -1, trapCount, steps); // -1 will mean infinite
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Hazard") && !isInvulnerable)
        {
            // 💥 Impact effect
            if (fireImpactEffect != null)
            {
                Instantiate(fireImpactEffect, transform.position, Quaternion.identity);
            }

            // 🔊 Sound
            if (hitSound != null)
            {
                AudioSource.PlayClipAtPoint(hitSound, transform.position);
            }

            StartCoroutine(HazardHit());
        }
    }

    IEnumerator HazardHit()
    {
        isInvulnerable = true;

        ui.ShowMessage("Hit by moving hazard!");

        if (GameModeManager.Instance != null &&
            GameModeManager.Instance.IsHardcore())
        {
            Die();
        }
        else
        {
            Respawn();
        }

        yield return new WaitForSeconds(invulnerabilityDuration);

        isInvulnerable = false;
    }

    void StopGame()
    {
        // Disable player movement
        canMove = false;

        // Stop stamina regen
        StaminaSystem stamina = GetComponent<StaminaSystem>();
        if (stamina != null)
            stamina.enabled = false;

        // Stop all hazards
        MovingHazard[] hazards = FindObjectsByType<MovingHazard>(FindObjectsSortMode.None);

        foreach (MovingHazard hazard in hazards)
        {
            hazard.enabled = false;
        }
    }

}