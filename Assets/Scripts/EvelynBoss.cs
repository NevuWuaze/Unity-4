using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EvelynBoss : MonoBehaviour
{
    // Live2D Model Reference (Cubism)
    public GameObject live2DModel;
    private Live2DManager live2DManager;

    // Expression states
    public enum ExpressionState { Calm, Anxious, Desperate, Broken, Victory, Defeat }
    public ExpressionState currentExpression = ExpressionState.Calm;

    // Attack patterns for different phases
    private Dictionary<BattleManager.BattlePhase, List<string>> attackPatterns;

    // Projectiles
    public GameObject diceProjectile;
    public GameObject cardProjectile;
    public GameObject cigarSmoke;

    // Attack timing
    public float attackInterval = 2f;
    private float lastAttackTime;

    // Dialogue system
    private List<string> phase1Dialogue = new List<string>
    {
        "Welcome to The Plot House, darling. Ready to lose your mind?",
        "I can see the doubt in your eyes already...",
        "Let's play a little game, shall we?",
        "Your mental stability looks... fragile.",
        "I do love breaking confident players like you."
    };

    private List<string> phase2Dialogue = new List<string>
    {
        "You're... actually fighting back? How amusing.",
        "This wasn't supposed to happen...",
        "My control is slipping... but not yet!",
        "You think you can break ME?",
        "I won't let you win this easily!"
    };

    private List<string> phase3Dialogue = new List<string>
    {
        "NO! This can't be happening!",
        "I'M GOING TO WIN, I HAVE TO WIN!",
        "MY CONTROL! IT'S SLIPPING!",
        "YOU'RE BREAKING ME! STOP!",
        "I WON'T LOSE! I CAN'T LOSE!"
    };

    private List<string> defeatDialogue = new List<string>
    {
        "No... this isn't how it ends...",
        "My beautiful casino... crumbling...",
        "The narrative... it's breaking...",
        "You... you broke me...",
        "The contract... it's void..."
    };

    void Start()
    {
        InitializeAttackPatterns();
        live2DManager = GetComponent<Live2DManager>();
    }

    public void Initialize()
    {
        currentExpression = ExpressionState.Calm;
        UpdateLive2DExpression();

        // Initial dialogue
        StartCoroutine(DeliverDialogue("Ah, fresh meat. Let's see how long you last."));
    }

    void InitializeAttackPatterns()
    {
        attackPatterns = new Dictionary<BattleManager.BattlePhase, List<string>>();

        // Phase 1 - Elegant, controlled attacks
        attackPatterns[BattleManager.BattlePhase.Phase1] = new List<string>
        {
            "DiceScatter",
            "CardFan",
            "CigarIntimidation",
            "MindGame"
        };

        // Phase 2 - More complex patterns
        attackPatterns[BattleManager.BattlePhase.Phase2] = new List<string>
        {
            "DiceStorm",
            "CardBarrage",
            "SmokeScreen",
            "DoubleMindGame"
        };

        // Phase 3 - Chaotic, desperate attacks
        attackPatterns[BattleManager.BattlePhase.Phase3] = new List<string>
        {
            "DiceFrenzy",
            "CardChaos",
            "DesperationBarrage",
            "FinalBreakdown"
        };
    }

    public IEnumerator PerformAttack(BattleManager.BattlePhase phase)
    {
        // Choose random attack pattern for current phase
        List<string> availableAttacks = attackPatterns[phase];
        string selectedAttack = availableAttacks[Random.Range(0, availableAttacks.Count)];

        // Deliver dialogue before attack
        yield return StartCoroutine(DeliverDialogue(GetRandomDialogue(phase)));

        // Execute attack
        yield return StartCoroutine(ExecuteAttack(selectedAttack, phase));

        // Update expression based on mental health
        BattleManager battleManager = FindObjectOfType<BattleManager>();
        if (battleManager != null)
        {
            UpdateExpression(battleManager.evelynMentalHealth);
        }
    }

    IEnumerator ExecuteAttack(string attackName, BattleManager.BattlePhase phase)
    {
        switch (attackName)
        {
            case "DiceScatter":
                yield return StartCoroutine(DiceScatterAttack());
                break;
            case "CardFan":
                yield return StartCoroutine(CardFanAttack());
                break;
            case "CigarIntimidation":
                yield return StartCoroutine(CigarIntimidation());
                break;
            case "MindGame":
                yield return StartCoroutine(MindGameAttack());
                break;
            case "DiceStorm":
                yield return StartCoroutine(DiceStormAttack());
                break;
            case "CardBarrage":
                yield return StartCoroutine(CardBarrageAttack());
                break;
            case "SmokeScreen":
                yield return StartCoroutine(SmokeScreenAttack());
                break;
            case "DoubleMindGame":
                yield return StartCoroutine(DoubleMindGameAttack());
                break;
            case "DiceFrenzy":
                yield return StartCoroutine(DiceFrenzyAttack());
                break;
            case "CardChaos":
                yield return StartCoroutine(CardChaosAttack());
                break;
            case "DesperationBarrage":
                yield return StartCoroutine(DesperationBarrage());
                break;
            case "FinalBreakdown":
                yield return StartCoroutine(FinalBreakdownAttack());
                break;
        }
    }

    // Phase 1 Attacks - Elegant and controlled
    IEnumerator DiceScatterAttack()
    {
        // Spawn dice projectiles in a controlled pattern
        for (int i = 0; i < 5; i++)
        {
            if (diceProjectile != null)
            {
                GameObject dice = Instantiate(diceProjectile, transform.position, Quaternion.identity);
                // Set direction towards player
                Vector2 direction = (FindObjectOfType<Player>().transform.position - transform.position).normalized;
                dice.GetComponent<Projectile>().direction = direction;
            }
            yield return new WaitForSeconds(0.3f);
        }
    }

    IEnumerator CardFanAttack()
    {
        // Fan of cards spreading out
        for (int i = 0; i < 7; i++)
        {
            if (cardProjectile != null)
            {
                GameObject card = Instantiate(cardProjectile, transform.position, Quaternion.identity);
                // Add fan spread movement
            }
            yield return new WaitForSeconds(0.2f);
        }
    }

    IEnumerator CigarIntimidation()
    {
        // Smoke effects and intimidation
        if (cigarSmoke != null)
        {
            Instantiate(cigarSmoke, transform.position, Quaternion.identity);
        }
        yield return new WaitForSeconds(1f);
    }

    IEnumerator MindGameAttack()
    {
        // Psychological attack - maybe screen effects
        yield return new WaitForSeconds(1.5f);
    }

    // Phase 2 Attacks - More intense
    IEnumerator DiceStormAttack()
    {
        for (int i = 0; i < 12; i++)
        {
            if (diceProjectile != null)
            {
                GameObject dice = Instantiate(diceProjectile, transform.position, Quaternion.identity);
            }
            yield return new WaitForSeconds(0.15f);
        }
    }

    IEnumerator CardBarrageAttack()
    {
        for (int i = 0; i < 15; i++)
        {
            if (cardProjectile != null)
            {
                GameObject card = Instantiate(cardProjectile, transform.position, Quaternion.identity);
            }
            yield return new WaitForSeconds(0.1f);
        }
    }

    IEnumerator SmokeScreenAttack()
    {
        for (int i = 0; i < 3; i++)
        {
            if (cigarSmoke != null)
            {
                Instantiate(cigarSmoke, transform.position, Quaternion.identity);
            }
            yield return new WaitForSeconds(0.5f);
        }
    }

    IEnumerator DoubleMindGameAttack()
    {
        yield return StartCoroutine(MindGameAttack());
        yield return new WaitForSeconds(0.5f);
        yield return StartCoroutine(MindGameAttack());
    }

    // Phase 3 Attacks - Chaotic and desperate
    IEnumerator DiceFrenzyAttack()
    {
        for (int i = 0; i < 20; i++)
        {
            if (diceProjectile != null)
            {
                GameObject dice = Instantiate(diceProjectile, transform.position, Quaternion.identity);
            }
            yield return new WaitForSeconds(0.08f);
        }
    }

    IEnumerator CardChaosAttack()
    {
        for (int i = 0; i < 25; i++)
        {
            if (cardProjectile != null)
            {
                GameObject card = Instantiate(cardProjectile, transform.position, Quaternion.identity);
            }
            yield return new WaitForSeconds(0.05f);
        }
    }

    IEnumerator DesperationBarrage()
    {
        // Mix of all projectiles in rapid succession
        for (int i = 0; i < 30; i++)
        {
            GameObject projectile = null;
            int randomType = Random.Range(0, 3);

            switch (randomType)
            {
                case 0:
                    projectile = diceProjectile;
                    break;
                case 1:
                    projectile = cardProjectile;
                    break;
                case 2:
                    projectile = cigarSmoke;
                    break;
            }

            if (projectile != null)
            {
                Instantiate(projectile, transform.position, Quaternion.identity);
            }
            yield return new WaitForSeconds(0.03f);
        }
    }

    IEnumerator FinalBreakdownAttack()
    {
        // Ultimate desperate attack
        yield return StartCoroutine(DesperationBarrage());
        yield return new WaitForSeconds(1f);
        yield return StartCoroutine(DiceFrenzyAttack());
    }

    public void UpdateExpression(int mentalHealth)
    {
        if (mentalHealth > 60)
        {
            currentExpression = ExpressionState.Calm;
        }
        else if (mentalHealth > 30)
        {
            currentExpression = ExpressionState.Anxious;
        }
        else if (mentalHealth > 0)
        {
            currentExpression = ExpressionState.Desperate;
        }
        else
        {
            currentExpression = ExpressionState.Broken;
        }

        UpdateLive2DExpression();
    }

    void UpdateLive2DExpression()
    {
        // Use Live2DManager for advanced Live2D Cubism integration
        if (live2DManager != null)
        {
            live2DManager.UpdateExpression(currentExpression);
        }
        else
        {
            // Fallback to basic Animator system
            if (live2DModel != null)
            {
                Animator animator = live2DModel.GetComponent<Animator>();
                if (animator != null)
                {
                    animator.SetInteger("Expression", (int)currentExpression);
                }
            }
        }
    }

    public void EnterPhase2()
    {
        currentExpression = ExpressionState.Anxious;
        UpdateLive2DExpression();
        StartCoroutine(DeliverDialogue("This... this isn't right. You're supposed to break, not me!"));
    }

    public void EnterPhase3()
    {
        currentExpression = ExpressionState.Desperate;
        UpdateLive2DExpression();
        StartCoroutine(DeliverDialogue("NO! I WON'T LET YOU WIN! I CAN'T LOSE CONTROL!"));
    }

    public void OnPlayerAttack()
    {
        // Evelyn heals slightly when player takes damage (feeds on suffering)
        BattleManager battleManager = FindObjectOfType<BattleManager>();
        if (battleManager != null)
        {
            battleManager.evelynMentalHealth += 5;
            battleManager.evelynMentalHealth = Mathf.Min(battleManager.maxMentalHealth, battleManager.evelynMentalHealth);
            battleManager.UpdateHealthUI();
        }
    }

    public void OnPlayerDefeat(int deathCount)
    {
        string dialogue = "";

        if (deathCount == 1)
        {
            dialogue = "First time dying? How disappointing. I barely had to try...";
        }
        else if (deathCount == 5)
        {
            dialogue = "You've turned defeat into routine. How monotonous. If you love the starting music so much, why not press Z and we can get on with our game?";
        }
        else if (deathCount > 5)
        {
            dialogue = "You were so close that time... yet here we are again.";
        }

        StartCoroutine(DeliverDialogue(dialogue));
    }

    public void OnPlayerVictory()
    {
        currentExpression = ExpressionState.Broken;
        UpdateLive2DExpression();

        StartCoroutine(DeliverDialogue("No... the narrative... it's breaking..."));
        StartCoroutine(ScriptBreakdownSequence());
    }

    IEnumerator ScriptBreakdownSequence()
    {
        // Visual effects for Evelyn losing control of the narrative
        yield return new WaitForSeconds(2f);

        // Screen glitches, text corruption effects
        // This would be implemented with Unity's Post Processing effects
    }

    IEnumerator DeliverDialogue(string message)
    {
        // Display dialogue on screen
        // This would integrate with a dialogue system
        Debug.Log($"Evelyn: {message}");
        yield return new WaitForSeconds(2f);
    }

    string GetRandomDialogue(BattleManager.BattlePhase phase)
    {
        List<string> dialogueList = phase1Dialogue;

        switch (phase)
        {
            case BattleManager.BattlePhase.Phase2:
                dialogueList = phase2Dialogue;
                break;
            case BattleManager.BattlePhase.Phase3:
                dialogueList = phase3Dialogue;
                break;
        }

        return dialogueList[Random.Range(0, dialogueList.Count)];
    }
}
