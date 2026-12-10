using UnityEngine;

[CreateAssetMenu(fileName = "EnvironmentSettings", menuName = "Game/EnvironmentSettings", order = 1)]
public class EnvironmentSettings : ScriptableObject
{
    public GameObject[] obstaclePrefabs;
    public GameObject[] treePrefabs;
    public GameObject[] rockPrefabs;

    public GameObject[] grassPrefabs;
    public float obstacleDensity = 1.0f;
    public float obstacleSpeed = 1.0f;
    public Color skyColor1 = new Color(0.5f, 0.5f, 0.5f, 1f).linear;
    public Color skyColor2 = new Color(0.5f, 0.5f, 0.5f, 1f).linear;
    public Color terrainColor = new Color(1f, 1f, 1f, 1f).linear;
}
