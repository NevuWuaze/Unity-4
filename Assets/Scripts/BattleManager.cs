using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class BattleManager : MonoBehaviour
{
    // Mental Health System (instead of traditional HP)
    public int playerMentalHealth = 80;
    public int evelynMentalHealth = 80;

    public int maxMentalHealth = 80;

    // UI References
    public Slider playerHealthBar;
    public Slider evelynHealthBar;
    public Text playerHealthText;
    public Text evelynHealthText;

    // Battle State
    public enum BattlePhase { Phase1, Phase2, Phase3 }
    public BattlePhase currentPhase = BattlePhase.Phase1;

    // Turn System
    public enum Turn { PlayerTurn, EvelynTurn }
    public Turn currentTurn = Turn.PlayerTurn;

    // Casino Menu Options
    public enum CasinoAction { Play, Fold, DoubleDown, Luck }
    public CasinoAction selectedAction;

    // References
    public EvelynBoss evelynBoss;
    public MusicSync musicSync;
    public Player player;
    public Live2DManager live2DManager;

    // Battle UI
    public GameObject battleUI;
    public GameObject casinoMenu;
    public Button[] casinoButtons;

    // Death counter for narrative
    public int deathCount = 0;

    void Start()
    {
        InitializeBattle();
        StartCoroutine(BattleLoop());
    }

    void InitializeBattle()
    {
        playerMentalHealth = maxMentalHealth;
        evelynMentalHealth = maxMentalHealth;
        UpdateHealthUI();

        // Initialize player
        if (player != null)
        {
            player.mentalHealth = maxMentalHealth;
        }

        // Initialize Evelyn
        if (evelynBoss != null)
        {
            evelynBoss.Initialize();
        }

        // Start music
        if (musicSync != null)
        {
            musicSync.StartBattleMusic();
        }
    }

    IEnumerator BattleLoop()
    {
        while (playerMentalHealth > 0 && evelynMentalHealth > 0)
        {
            if (currentTurn == Turn.PlayerTurn)
            {
                yield return StartCoroutine(PlayerTurn());
            }
            else
            {
                yield return StartCoroutine(EvelynTurn());
            }
        }

        // Battle ended
        yield return StartCoroutine(EndBattle());
    }

    IEnumerator PlayerTurn()
    {
        // Show casino menu
        ShowCasinoMenu();

        // Wait for player input
        while (selectedAction == CasinoAction.Play) // Default state
        {
            yield return null;
        }

        // Execute player action
        yield return StartCoroutine(ExecutePlayerAction(selectedAction));

        // Switch to Evelyn's turn
        currentTurn = Turn.EvelynTurn;
        selectedAction = CasinoAction.Play; // Reset
    }

    IEnumerator EvelynTurn()
    {
        // Evelyn attacks
        if (evelynBoss != null)
        {
            yield return StartCoroutine(evelynBoss.PerformAttack(currentPhase));
        }

        // Check phase transitions
        CheckPhaseTransition();

        // Switch back to player turn
        currentTurn = Turn.PlayerTurn;
    }

    IEnumerator ExecutePlayerAction(CasinoAction action)
    {
        switch (action)
        {
            case CasinoAction.Play:
                // Attack with "Truth" - basic attack
                yield return StartCoroutine(AttackEvelyn(15));
                break;

            case CasinoAction.DoubleDown:
                // Risk-reward attack - more damage but vulnerability
                yield return StartCoroutine(DoubleDownAttack());
                break;

            case CasinoAction.Fold:
                // Defense - reduce incoming damage
                yield return StartCoroutine(Defend());
                break;

            case CasinoAction.Luck:
                // Random heal
                yield return StartCoroutine(LuckHeal());
                break;
        }

        // Update Evelyn's expression based on her mental health
        if (evelynBoss != null)
        {
            evelynBoss.UpdateExpression(evelynMentalHealth);
        }
    }

    IEnumerator AttackEvelyn(int damage)
    {
        // Player attacks with "Truth"
        evelynMentalHealth -= damage;
        evelynMentalHealth = Mathf.Max(0, evelynMentalHealth);

        UpdateHealthUI();

        // Evelyn heals slightly when player takes damage (she feeds on suffering)
        if (evelynBoss != null)
        {
            evelynBoss.OnPlayerAttack();
        }

        yield return new WaitForSeconds(1f);
    }

    IEnumerator DoubleDownAttack()
    {
        // More damage but player becomes vulnerable
        yield return StartCoroutine(AttackEvelyn(25));

        // Player becomes vulnerable for next few seconds
        if (player != null)
        {
            player.SetVulnerable(true);
        }

        yield return new WaitForSeconds(1f);
    }

    IEnumerator Defend()
    {
        // Reduce damage for next turn
        // This would be handled in Evelyn's attack method
        yield return new WaitForSeconds(0.5f);
    }

    IEnumerator LuckHeal()
    {
        // Random heal based on dice roll
        int diceRoll = Random.Range(1, 7); // 1-6
        int healAmount = diceRoll * 10;

        playerMentalHealth += healAmount;
        playerMentalHealth = Mathf.Min(maxMentalHealth, playerMentalHealth);

        // Update player script
        if (player != null)
        {
            player.mentalHealth = playerMentalHealth;
        }

        UpdateHealthUI();

        yield return new WaitForSeconds(1f);
    }

    IEnumerator VulnerabilityPeriod(float duration)
    {
        // Player takes double damage during this period
        // This would affect the next Evelyn attack
        yield return new WaitForSeconds(duration);
    }

    void CheckPhaseTransition()
    {
        if (evelynMentalHealth <= 60 && currentPhase == BattlePhase.Phase1)
        {
            currentPhase = BattlePhase.Phase2;
            if (evelynBoss != null)
            {
                evelynBoss.EnterPhase2();
            }
        }
        else if (evelynMentalHealth <= 30 && currentPhase == BattlePhase.Phase2)
        {
            currentPhase = BattlePhase.Phase3;
            if (evelynBoss != null)
            {
                evelynBoss.EnterPhase3();
            }
        }
    }

    IEnumerator EndBattle()
    {
        if (playerMentalHealth <= 0)
        {
            // Player lost
            deathCount++;
            yield return StartCoroutine(PlayerDefeat());
        }
        else
        {
            // Player won
            yield return StartCoroutine(PlayerVictory());
        }
    }

    IEnumerator PlayerDefeat()
    {
        // Handle player defeat
        if (evelynBoss != null)
        {
            evelynBoss.OnPlayerDefeat(deathCount);
        }

        yield return new WaitForSeconds(3f);

        // Restart battle or show game over
        InitializeBattle();
        StartCoroutine(BattleLoop());
    }

    IEnumerator PlayerVictory()
    {
        // Handle player victory
        if (evelynBoss != null)
        {
            evelynBoss.OnPlayerVictory();
        }

        yield return new WaitForSeconds(5f);

        // Show ending choice
        yield return StartCoroutine(ShowEndingChoice());
    }

    IEnumerator ShowEndingChoice()
    {
        // Present player with choice to erase Evelyn or forgive her
        // This would lead to different endings
        yield return null;
    }

    void UpdateHealthUI()
    {
        if (playerHealthBar != null)
        {
            playerHealthBar.value = (float)playerMentalHealth / maxMentalHealth;
        }
        if (evelynHealthBar != null)
        {
            evelynHealthBar.value = (float)evelynMentalHealth / maxMentalHealth;
        }

        if (playerHealthText != null)
        {
            playerHealthText.text = $"Mental Health: {playerMentalHealth}/{maxMentalHealth}";
        }
        if (evelynHealthText != null)
        {
            evelynHealthText.text = $"Evelyn's Mental Health: {evelynMentalHealth}/{maxMentalHealth}";
        }

        // Update BattleUI if it exists
        BattleUI battleUI = FindObjectOfType<BattleUI>();
        if (battleUI != null)
        {
            battleUI.UpdateHealthBars(playerMentalHealth, evelynMentalHealth, maxMentalHealth);
        }
    }

    void ShowCasinoMenu()
    {
        if (casinoMenu != null)
        {
            casinoMenu.SetActive(true);
        }

        // Also show BattleUI casino menu if it exists
        BattleUI battleUI = FindObjectOfType<BattleUI>();
        if (battleUI != null)
        {
            battleUI.ShowCasinoMenu();
        }
    }

    public void SelectAction(int actionIndex)
    {
        selectedAction = (CasinoAction)actionIndex;
        if (casinoMenu != null)
        {
            casinoMenu.SetActive(false);
        }

        // Also hide BattleUI casino menu if it exists
        BattleUI battleUI = FindObjectOfType<BattleUI>();
        if (battleUI != null)
        {
            battleUI.HideCasinoMenu();
        }
    }
}
