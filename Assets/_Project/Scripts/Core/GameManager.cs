using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private GameState currentState;

    public GamePhase CurrentPhase => currentState.Phase;

    private void Awake()
    {
    }

    private void Update()
    {
    }

    public void ChangeState(GameState newState)
    {
    }

    public void StartGame()
    {
    }

    public void RestartGame()
    {
    }

    public void QuitToMenu()
    {
    }

    public void LoadScene(string sceneName)
    {
    }
}
