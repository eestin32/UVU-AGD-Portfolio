using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class ScoreCounterBehavior : MonoBehaviour
{
    [SerializeField] private GameStateChannel gameStateChannel;
    [SerializeField] private SingleUniversalValue highscore;
    [SerializeField] private float scaleDuration = 1f;
    [SerializeField] private float scaleMultiplier = 1.5f;
    private TextMeshProUGUI scoreText;
    private float defaultFontSize;
    private float bigFontSize;
    private Coroutine counterRoutine;
    public int score = 0;

    private void Start()
    {
        scoreText = GetComponent<TextMeshProUGUI>();
        defaultFontSize = scoreText.fontSize;
        bigFontSize = defaultFontSize * scaleMultiplier;
        if (highscore.IntValue > 0)
        {
            scoreText.enabled = true;
            scoreText.text = ("High score: " + highscore.IntValue.ToString());
        }
        else
        {
            scoreText.enabled = false;
        }
    }
    private void OnEnable()
    {
        if (gameStateChannel == null) return;
        gameStateChannel.OnStart += OnStart;
        gameStateChannel.OnRestart += OnRestart;
        gameStateChannel.OnDeath += OnDeath;
    }

    private void OnDisable()
    {
        if (gameStateChannel == null) return;
        gameStateChannel.OnStart -= OnStart;
        gameStateChannel.OnRestart -= OnRestart;
        gameStateChannel.OnDeath -= OnDeath;
    }
    private void OnStart()
    {
        score = 0;
        scoreText.enabled = true;
        counterRoutine = StartCoroutine(ScoreCounter());
    }

    private void OnDeath()
    {
        StopCoroutine(counterRoutine);
        if (int.Parse(scoreText.text) > highscore.IntValue)
        {
            scoreText.text = (scoreText.text + "\nNew High Score!");
            highscore.IntValue = score;
        }
    }

    private void OnRestart()
    {
        StopAllCoroutines();
        scoreText.fontSize = defaultFontSize;
        scoreText.text = ("High score: " + highscore.IntValue.ToString());
    } 
    IEnumerator ScoreCounter()
    {
        while (true)
        {
            scoreText.text = score.ToString();
            yield return new WaitForSeconds(1f);
            StartCoroutine(IncrementScore());
        }
    }
    private float CalculateLerp(float timeElapsed, float duration)
    {
        return 1 - Mathf.Pow((timeElapsed - duration) / duration, 2);
    }
    IEnumerator IncrementScore()
    {
        score++;
        float timeElapsed = 0f;
        while (timeElapsed < scaleDuration)
        {
            timeElapsed += Time.deltaTime;
            scoreText.fontSize = Mathf.Lerp(bigFontSize, defaultFontSize, CalculateLerp(timeElapsed, scaleDuration));
            yield return null; // Wait for the next frame
        }
    }
}
