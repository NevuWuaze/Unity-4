using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Live2DManager : MonoBehaviour
{
    // Live2D Cubism model reference
    public GameObject evelynLive2DModel;

    // Expression parameters (Cubism SDK integration)
    private Dictionary<string, float> expressionParameters;

    // Eye animations (casino slot machine style)
    public enum EyeState { Normal, Spinning, Glitch, Broken }
    public EyeState currentEyeState = EyeState.Normal;

    // Cigar smoke colors based on mood
    public Color calmSmokeColor = new Color(0.8f, 0.6f, 0.4f);    // Warm brown
    public Color anxiousSmokeColor = new Color(0.9f, 0.5f, 0.3f);  // Orange-red
    public Color desperateSmokeColor = new Color(1f, 0.2f, 0.2f);  // Red
    public Color brokenSmokeColor = new Color(0.3f, 0.3f, 0.3f);   // Gray

    // Particle systems for effects
    public ParticleSystem cigarSmoke;
    public ParticleSystem eyeGlow;
    public ParticleSystem auraEffect;

    void Start()
    {
        InitializeExpressionParameters();
        InitializeLive2DModel();
    }

    void InitializeExpressionParameters()
    {
        expressionParameters = new Dictionary<string, float>();

        // Basic facial expressions
        expressionParameters.Add("Smile", 0f);
        expressionParameters.Add("Frown", 0f);
        expressionParameters.Add("Eyebrows", 0f);
        expressionParameters.Add("Eyes", 0f);
        expressionParameters.Add("Mouth", 0f);

        // Emotional states
        expressionParameters.Add("Confidence", 1f);
        expressionParameters.Add("Anxiety", 0f);
        expressionParameters.Add("Rage", 0f);
        expressionParameters.Add("Despair", 0f);
    }

    void InitializeLive2DModel()
    {
        if (evelynLive2DModel != null)
        {
            // Initialize Cubism model
            // This would integrate with Live2D Cubism SDK
            SetCalmExpression();
        }
    }

    public void UpdateExpression(EvelynBoss.ExpressionState expressionState)
    {
        switch (expressionState)
        {
            case EvelynBoss.ExpressionState.Calm:
                SetCalmExpression();
                break;
            case EvelynBoss.ExpressionState.Anxious:
                SetAnxiousExpression();
                break;
            case EvelynBoss.ExpressionState.Desperate:
                SetDesperateExpression();
                break;
            case EvelynBoss.ExpressionState.Broken:
                SetBrokenExpression();
                break;
            case EvelynBoss.ExpressionState.Victory:
                SetVictoryExpression();
                break;
            case EvelynBoss.ExpressionState.Defeat:
                SetDefeatExpression();
                break;
        }
    }

    void SetCalmExpression()
    {
        // Confident, in-control expression
        SetExpressionParameter("Smile", 0.7f);
        SetExpressionParameter("Confidence", 1f);
        SetExpressionParameter("Anxiety", 0f);
        SetExpressionParameter("Rage", 0f);

        UpdateEyeState(EyeState.Normal);
        UpdateSmokeColor(calmSmokeColor);
    }

    void SetAnxiousExpression()
    {
        // Nervous, uncertain expression
        SetExpressionParameter("Smile", 0.2f);
        SetExpressionParameter("Frown", 0.5f);
        SetExpressionParameter("Confidence", 0.3f);
        SetExpressionParameter("Anxiety", 0.8f);

        UpdateEyeState(EyeState.Normal);
        UpdateSmokeColor(anxiousSmokeColor);
    }

    void SetDesperateExpression()
    {
        // Angry, desperate expression
        SetExpressionParameter("Frown", 1f);
        SetExpressionParameter("Confidence", 0.1f);
        SetExpressionParameter("Anxiety", 0.6f);
        SetExpressionParameter("Rage", 0.9f);

        UpdateEyeState(EyeState.Spinning);
        UpdateSmokeColor(desperateSmokeColor);
    }

    void SetBrokenExpression()
    {
        // Defeated, broken expression
        SetExpressionParameter("Frown", 0.8f);
        SetExpressionParameter("Confidence", 0f);
        SetExpressionParameter("Despair", 1f);
        SetExpressionParameter("Rage", 0.2f);

        UpdateEyeState(EyeState.Glitch);
        UpdateSmokeColor(brokenSmokeColor);
    }

    void SetVictoryExpression()
    {
        // Triumphant expression
        SetExpressionParameter("Smile", 1f);
        SetExpressionParameter("Confidence", 1f);
        SetExpressionParameter("Rage", 0f);

        UpdateEyeState(EyeState.Normal);
        UpdateSmokeColor(calmSmokeColor);
    }

    void SetDefeatExpression()
    {
        // Defeated expression
        SetExpressionParameter("Frown", 1f);
        SetExpressionParameter("Confidence", 0f);
        SetExpressionParameter("Despair", 1f);

        UpdateEyeState(EyeState.Broken);
        UpdateSmokeColor(brokenSmokeColor);
    }

    void SetExpressionParameter(string parameterName, float value)
    {
        if (expressionParameters.ContainsKey(parameterName))
        {
            expressionParameters[parameterName] = value;
        }

        // Apply to Live2D model
        ApplyToLive2DModel(parameterName, value);
    }

    void ApplyToLive2DModel(string parameterName, float value)
    {
        // This would integrate with Live2D Cubism SDK
        // For example:
        // CubismParameter parameter = evelynLive2DModel.GetComponent<CubismModel>().Parameters.FindById(parameterName);
        // if (parameter != null) parameter.Value = value;
    }

    void UpdateEyeState(EyeState newState)
    {
        currentEyeState = newState;

        switch (newState)
        {
            case EyeState.Normal:
                // Normal eye animation
                break;
            case EyeState.Spinning:
                StartCoroutine(SpinEyes());
                break;
            case EyeState.Glitch:
                StartCoroutine(GlitchEyes());
                break;
            case EyeState.Broken:
                // Broken/glitched eye effect
                break;
        }
    }

    IEnumerator SpinEyes()
    {
        // Casino slot machine spinning effect
        float spinDuration = 2f;
        float startTime = Time.time;

        while (Time.time - startTime < spinDuration)
        {
            // Rapid spinning animation
            yield return new WaitForSeconds(0.1f);
        }

        // Stop spinning
        UpdateEyeState(EyeState.Normal);
    }

    IEnumerator GlitchEyes()
    {
        // Glitch effect when losing control
        int glitchCount = 5;

        for (int i = 0; i < glitchCount; i++)
        {
            // Random glitch effect
            yield return new WaitForSeconds(0.1f);
        }
    }

    void UpdateSmokeColor(Color newColor)
    {
        if (cigarSmoke != null)
        {
            var main = cigarSmoke.main;
            main.startColor = newColor;
        }
    }

    public void TriggerSpecialAnimation(string animationName)
    {
        switch (animationName)
        {
            case "Laugh":
                StartCoroutine(LaughAnimation());
                break;
            case "AngryGesture":
                StartCoroutine(AngryGesture());
                break;
            case "DefeatCollapse":
                StartCoroutine(DefeatCollapse());
                break;
            case "VictoryPose":
                StartCoroutine(VictoryPose());
                break;
        }
    }

    IEnumerator LaughAnimation()
    {
        // Confident laugh animation
        SetExpressionParameter("Smile", 1f);
        yield return new WaitForSeconds(1f);
        SetExpressionParameter("Smile", 0.7f);
    }

    IEnumerator AngryGesture()
    {
        // Angry gesture animation
        SetExpressionParameter("Rage", 1f);
        yield return new WaitForSeconds(0.5f);
        SetExpressionParameter("Rage", 0.9f);
    }

    IEnumerator DefeatCollapse()
    {
        // Dramatic defeat animation
        SetExpressionParameter("Despair", 1f);
        yield return new WaitForSeconds(2f);
    }

    IEnumerator VictoryPose()
    {
        // Victory pose animation
        SetExpressionParameter("Confidence", 1f);
        SetExpressionParameter("Smile", 1f);
        yield return new WaitForSeconds(1.5f);
    }

    // Narrative breakdown effects
    public IEnumerator ScriptBreakdownEffect()
    {
        // Visual effects when Evelyn loses control of the narrative
        StartCoroutine(GlitchEyes());

        // Screen distortion effects
        // Text corruption
        // Reality breaking effects

        yield return new WaitForSeconds(3f);
    }
}
