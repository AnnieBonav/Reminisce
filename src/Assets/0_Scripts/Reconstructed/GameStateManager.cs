// Stand-in written from how the rest of the project uses this class: the original was never committed.
// If you find the original (check Assets/OtherAssets on the computer where the game was made), delete this
// folder and use it instead.
using System;

public enum GameState { Gameplay, Paused }

public class GameStateManager
{
    private static GameStateManager _instance;
    public static GameStateManager Instance => _instance ?? (_instance = new GameStateManager());

    public GameState CurrentGameState { get; private set; }
    public event Action<GameState> OnGameStateChanged;

    public void SetState(GameState newGameState)
    {
        if (newGameState == CurrentGameState) return;

        CurrentGameState = newGameState;
        OnGameStateChanged?.Invoke(newGameState);
    }
}
