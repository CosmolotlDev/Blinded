using UnityEngine;

// Call functions on Minigame Handler
public class MinigameHandler : MonoBehaviour
{
    
    public Minigame currentGame;

    public void StartMinigame(Minigame minigame)
    {
        if (currentGame) return;
        currentGame.StartGame();
        currentGame = minigame;
    }

    public void EndMinigame()
    {
        if (!currentGame) return;
        currentGame.EndGame();
        currentGame = null;
    }

}
