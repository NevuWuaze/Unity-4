using UnityEngine;
using System.Collections;

public class MusicSync : MonoBehaviour
{
    // Audio references
    public AudioSource battleMusic;
    public AudioSource soundEffects;

    // Beat timing (adjust based on your music BPM)
    public float bpm = 120f;
    private float beatInterval;
    private float nextBeatTime;

    // Beat events
    public delegate void BeatAction();
    public event BeatAction OnBeat;
    public event BeatAction OnHalfBeat;
    public event BeatAction OnQuarterBeat;

    // Music phases
    public enum MusicPhase { Phase1, Phase2, Phase3, Climax }
    public MusicPhase currentMusicPhase = MusicPhase.Phase1;

    void Start()
    {
        // Calculate beat timing
        beatInterval = 60f / bpm;
        nextBeatTime = Time.time + beatInterval;
    }

    void Update()
    {
        // Check for beat events
        if (Time.time >= nextBeatTime)
        {
            TriggerBeat();
            nextBeatTime += beatInterval;
        }

        // Check for subdivision beats
        float halfBeatTime = nextBeatTime - (beatInterval / 2f);
        float quarterBeatTime = nextBeatTime - (beatInterval / 4f);

        if (Time.time >= halfBeatTime && Time.time < halfBeatTime + 0.1f)
        {
            if (OnHalfBeat != null)
            {
                OnHalfBeat();
            }
        }

        if (Time.time >= quarterBeatTime && Time.time < quarterBeatTime + 0.1f)
        {
            if (OnQuarterBeat != null)
            {
                OnQuarterBeat();
            }
        }
    }

    void TriggerBeat()
    {
        // Trigger main beat event
        if (OnBeat != null)
        {
            OnBeat();
        }

        // Visual beat indicator (optional)
        StartCoroutine(BeatFlash());
    }

    IEnumerator BeatFlash()
    {
        // Flash effect on beat
        // This could trigger visual effects or attack patterns
        yield return new WaitForSeconds(0.1f);
    }

    public void StartBattleMusic()
    {
        if (battleMusic != null)
        {
            battleMusic.Play();
            currentMusicPhase = MusicPhase.Phase1;
        }
    }

    public void TransitionToPhase2()
    {
        currentMusicPhase = MusicPhase.Phase2;
        // Change music intensity or layer
        StartCoroutine(MusicTransition());
    }

    public void TransitionToPhase3()
    {
        currentMusicPhase = MusicPhase.Phase3;
        // More intense music
        StartCoroutine(MusicTransition());
    }

    public void StartClimax()
    {
        currentMusicPhase = MusicPhase.Climax;
        // Final intense section
        StartCoroutine(MusicTransition());
    }

    IEnumerator MusicTransition()
    {
        // Smooth music transition effects
        // This could involve crossfading, adding layers, or changing tempo
        yield return new WaitForSeconds(1f);
    }

    // Get current beat progress (0-1)
    public float GetBeatProgress()
    {
        return (Time.time - (nextBeatTime - beatInterval)) / beatInterval;
    }

    // Check if we're on a beat
    public bool IsOnBeat(float tolerance = 0.1f)
    {
        float beatProgress = GetBeatProgress();
        return beatProgress >= (1f - tolerance) || beatProgress <= tolerance;
    }

    // Synchronize attacks with music
    public IEnumerator SynchronizedAttack(float beatsToWait, System.Action attackAction)
    {
        float waitTime = beatsToWait * beatInterval;
        yield return new WaitForSeconds(waitTime);

        // Execute attack on beat
        attackAction();
    }

    // Create rhythm-based attack patterns
    public IEnumerator RhythmAttackPattern(int beatsPerAttack, int numberOfAttacks, System.Action attackAction)
    {
        for (int i = 0; i < numberOfAttacks; i++)
        {
            yield return StartCoroutine(SynchronizedAttack(beatsPerAttack, attackAction));
        }
    }
}
