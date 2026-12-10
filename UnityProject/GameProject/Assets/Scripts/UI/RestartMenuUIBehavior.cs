using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class RestartMenuUIBehavior : MonoBehaviour
{
    [SerializeField] private GameStateChannel gameStateChannel;
    [SerializeField] private Vector3 moveDirection;
    [SerializeField] private float moveAmount = 200f;
    [SerializeField] private float moveDuration = 1f;
    private Button button;
    private Transform transform;
    private Vector2 default_position;
    private Vector2 off_position;
    void Start()
    {
        transform = GetComponent<Transform>();
        moveDirection = moveDirection.normalized;
        default_position = transform.position;
        off_position = default_position + (Vector2)moveDirection * moveAmount * new Vector2(Screen.height / 750, Screen.width / 1000);
        if (TryGetComponent<Button>(out Button component))
        {
            button = component;
        }
        OnRestart(); // move off screen and disable button on start)
    }

    private void OnEnable()
    {
        if (gameStateChannel == null) return;
        gameStateChannel.OnRestart += OnRestart;
        gameStateChannel.OnDeath += OnDeath;
    }

    private void OnDisable()
    {
        if (gameStateChannel == null) return;
        gameStateChannel.OnRestart -= OnRestart;
        gameStateChannel.OnDeath -= OnDeath;
    }
    private void OnRestart()
    {
        StartCoroutine(Move(default_position, off_position)); // move off screen
        button.interactable = false;
    }
    private void OnDeath()
    {
        StartCoroutine(Move(off_position, default_position)); // move on screen
        button.interactable = true;
    }
    private float CalculateLerp(float timeElapsed, float duration)
    {
        return (Mathf.Sin(timeElapsed * (Mathf.PI/duration) - Mathf.PI/2) + 1) / 2;
    }
    private IEnumerator Move(Vector2 from_position, Vector2 to_position)
    {
        float timeElapsed = 0f;
        while (timeElapsed < moveDuration)
        {
            timeElapsed += Time.deltaTime;
            transform.position = Vector2.Lerp(from_position, to_position, CalculateLerp(timeElapsed, moveDuration));
            yield return null;
        }
    }
}
