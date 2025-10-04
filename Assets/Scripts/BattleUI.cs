using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class BattleUI : MonoBehaviour
{
    // Health bars
    public Slider playerMentalHealthBar;
    public Slider evelynMentalHealthBar;
    public Text playerHealthText;
    public Text evelynHealthText;

    // Casino menu
    public GameObject casinoMenuPanel;
    public Button playButton;      // "Jugar" - Attack
    public Button foldButton;      // "Retirarse" - Defend
    public Button doubleDownButton; // "Doblar Apuesta" - Risk/Reward
    public Button luckButton;      // "Suerte" - Random Heal

    // Casino menu button texts
    public Text playButtonText;
    public Text foldButtonText;
    public Text doubleDownButtonText;
    public Text luckButtonText;

    // Dialogue system
    public Text dialogueText;
    public GameObject dialoguePanel;
    public float dialogueDisplayTime = 3f;

    // Battle manager reference
    private BattleManager battleManager;

    void Start()
    {
        battleManager = FindObjectOfType<BattleManager>();
        InitializeCasinoMenu();
        HideCasinoMenu();
    }

    void InitializeCasinoMenu()
    {
        // Set up casino-themed button labels
        if (playButtonText != null)
            playButtonText.text = "♠ Jugar\n(Attack)";

        if (foldButtonText != null)
            foldButtonText.text = "♥ Retirarse\n(Defend)";

        if (doubleDownButtonText != null)
            doubleDownButtonText.text = "♦ Doblar Apuesta\n(Risk/Reward)";

        if (luckButtonText != null)
            luckButtonText.text = "♣ Suerte\n(Random Heal)";

        // Add button listeners
        if (playButton != null)
            playButton.onClick.AddListener(() => SelectAction(0));

        if (foldButton != null)
            foldButton.onClick.AddListener(() => SelectAction(1));

        if (doubleDownButton != null)
            doubleDownButton.onClick.AddListener(() => SelectAction(2));

        if (luckButton != null)
            luckButton.onClick.AddListener(() => SelectAction(3));
    }

    public void UpdateHealthBars(int playerHealth, int evelynHealth, int maxHealth)
    {
        if (playerMentalHealthBar != null)
        {
            playerMentalHealthBar.maxValue = maxHealth;
            playerMentalHealthBar.value = playerHealth;
        }

        if (evelynMentalHealthBar != null)
        {
            evelynMentalHealthBar.maxValue = maxHealth;
            evelynMentalHealthBar.value = evelynHealth;
        }

        if (playerHealthText != null)
        {
            playerHealthText.text = $"Mental Health: {playerHealth}/{maxHealth}";
        }

        if (evelynHealthText != null)
        {
            evelynHealthText.text = $"Evelyn's Mental Health: {evelynHealth}/{maxHealth}";
        }
    }

    public void ShowCasinoMenu()
    {
        if (casinoMenuPanel != null)
        {
            casinoMenuPanel.SetActive(true);
            StartCoroutine(MenuAnimation());
        }
    }

    public void HideCasinoMenu()
    {
        if (casinoMenuPanel != null)
        {
            casinoMenuPanel.SetActive(false);
        }
    }

    IEnumerator MenuAnimation()
    {
        // Add casino-style animations
        // Cards flipping in, chips stacking, etc.
        yield return new WaitForSeconds(0.5f);
    }

    void SelectAction(int actionIndex)
    {
        if (battleManager != null)
        {
            battleManager.SelectAction(actionIndex);
            HideCasinoMenu();
        }
    }

    public void ShowDialogue(string message, string speaker = "Evelyn")
    {
        if (dialoguePanel != null && dialogueText != null)
        {
            dialoguePanel.SetActive(true);
            dialogueText.text = $"{speaker}: {message}";
            StartCoroutine(HideDialogueAfterDelay());
        }
    }

    IEnumerator HideDialogueAfterDelay()
    {
        yield return new WaitForSeconds(dialogueDisplayTime);
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
    }

    public void ShowPhaseTransition(string phaseName)
    {
        ShowDialogue($"Entering {phaseName}...", "System");
    }

    public void ShowVictoryMessage()
    {
        ShowDialogue("Victory! Evelyn's mental stability is breaking...", "System");
    }

    public void ShowDefeatMessage(int deathCount)
    {
        string message = "";

        switch (deathCount)
        {
            case 1:
                message = "First time dying? How disappointing...";
                break;
            case 5:
                message = "You've turned defeat into routine. How monotonous...";
                break;
            default:
                message = "Another defeat... Evelyn seems to be enjoying this.";
                break;
        }

        ShowDialogue(message, "Evelyn");
    }

    // Casino-themed visual effects
    public void FlashOnBeat()
    {
        // Flash casino lights on beat
        StartCoroutine(BeatFlashEffect());
    }

    IEnumerator BeatFlashEffect()
    {
        // Visual beat indicator
        // Flash casino lights, highlight buttons, etc.
        yield return new WaitForSeconds(0.1f);
    }

    public void ShowDamageNumbers(int damage, Vector3 position, bool isPlayer = false)
    {
        // Create floating damage numbers
        StartCoroutine(FloatingDamageText(damage, position, isPlayer));
    }

    IEnumerator FloatingDamageText(int damage, Vector3 position, bool isPlayer)
    {
        // Create and animate damage text
        // This would instantiate text objects that float upward
        yield return new WaitForSeconds(1f);
    }

    // Tutorial system disguised as Evelyn's commentary
    public void ShowTutorialDialogue()
    {
        StartCoroutine(TutorialSequence());
    }

    IEnumerator TutorialSequence()
    {
        ShowDialogue("You have four options... like in any good casino table: Play, Fold, Double Down, or leave it to Luck.", "Evelyn");
        yield return new WaitForSeconds(4f);

        ShowDialogue("Let's see if you know how to play your cards...", "Evelyn");
        yield return new WaitForSeconds(3f);

        // Highlight each button as Evelyn explains
        ShowDialogue("♠ Play - Your basic attack, dealing emotional damage.", "Evelyn");
        yield return new WaitForSeconds(3f);

        ShowDialogue("♥ Fold - Defend yourself, reducing incoming damage.", "Evelyn");
        yield return new WaitForSeconds(3f);

        ShowDialogue("♦ Double Down - Risk it all for greater damage, but you'll be vulnerable.", "Evelyn");
        yield return new WaitForSeconds(3f);

        ShowDialogue("♣ Luck - Roll the dice for random healing.", "Evelyn");
        yield return new WaitForSeconds(3f);
    }
}
