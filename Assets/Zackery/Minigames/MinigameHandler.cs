using UnityEngine;

public class MinigameHandler : MonoBehaviour
{
    
    public Minigame currentGame;

    public void StartMinigame(Minigame minigame)
    {
        if (currentGame) return;
        currentGame = minigame;
        currentGame.StartGame();
    }

    public void EndMinigame()
    {
        
    }

}
