using System.Collections;
using UnityEngine;

public class EnvironmentCycler : MonoBehaviour
{
    [SerializeField] private GameStateChannel gameStateChannel;
    [SerializeField] private GameEnvironments gameEnvironments;
    
    void Start()
    {
        gameEnvironments.current = gameEnvironments.list[0];
        setVariablesInstant();
    }
    private void OnEnable()
    {
        if (gameStateChannel == null) return;
        gameStateChannel.OnStart += OnStart;
        gameStateChannel.OnDeath += OnDeath;
        gameStateChannel.OnRestart += OnRestart;
    }

    private void OnDisable()
    {
        if (gameStateChannel == null) return;
        gameStateChannel.OnStart -= OnStart;
        gameStateChannel.OnDeath -= OnDeath;
        gameStateChannel.OnRestart -= OnRestart;
    }
    private void OnStart()
    {
        StartCoroutine(EnvironmentCycle());
    }
    private void OnDeath()
    {
        StopAllCoroutines();
    }
    private void OnRestart()
    {
        gameEnvironments.current = gameEnvironments.list[0];
        setVariablesInstant();
    }
    IEnumerator SetVariables()
    {
        float timeElapsed = 0f;
        float duration = 3f;
        Color topColor = gameEnvironments.current.skyColor1.linear;
        Color bottomColor = gameEnvironments.current.skyColor2.linear;
        while (timeElapsed < duration)
        {
            timeElapsed += Time.deltaTime;
            float t = timeElapsed / duration;
            Shader.SetGlobalColor("_TopColor", Color.Lerp(Shader.GetGlobalColor("_TopColor"), topColor, t));
            Shader.SetGlobalColor("_BottomColor", Color.Lerp(Shader.GetGlobalColor("_BottomColor"), bottomColor, t));
            RenderSettings.ambientSkyColor = Color.Lerp(RenderSettings.ambientSkyColor, topColor, t);
            RenderSettings.ambientEquatorColor = Color.Lerp(RenderSettings.ambientEquatorColor, bottomColor, t);
            RenderSettings.ambientGroundColor = Color.Lerp(RenderSettings.ambientGroundColor, gameEnvironments.current.terrainColor.linear, t);
            yield return null;
        }
        setVariablesInstant();
    }
    private void setVariablesInstant()
    {
        Color topColor = gameEnvironments.current.skyColor1.linear;
        Color bottomColor = gameEnvironments.current.skyColor2.linear;

        Shader.SetGlobalColor("_TopColor", topColor);
        Shader.SetGlobalColor("_BottomColor", bottomColor);

        RenderSettings.ambientSkyColor = topColor;
        RenderSettings.ambientEquatorColor = bottomColor;
        RenderSettings.ambientGroundColor = gameEnvironments.current.terrainColor.linear;
    }
    IEnumerator EnvironmentCycle()
    {
        while (true)
        {
            yield return new WaitForSeconds(5f);
            int randomIndex = Random.Range(0, gameEnvironments.list.Length);
            gameEnvironments.current = gameEnvironments.list[randomIndex];
            StartCoroutine(SetVariables());
        }
    }
}