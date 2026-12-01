using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GatherGame : Minigame
{

    public StringIntDictionary goal;
    public IntData timer;
    public TagsInZone tagsInZone;
    public UnityEvent onWin, onLoose, onStartGame, onEndGame;

    private bool hasWon = false;
    private bool hasStarted = false;
    public override bool isActive { get; set; } = false;

    public override void StartGame()
    {
        if (hasStarted) return;
        hasStarted = true;
        isActive = true;
        onStartGame.Invoke();
        CheckIfWin(); // Check if all ingrediants are the before game starts

    }

    public override void EndGame()
    {
        if (!isActive) return;
        onEndGame.Invoke();

    }

    public void CheckIfWin()
    {
        if (!isActive) return;
        if (!tagsInZone) return;

        foreach (KeyValuePair<string, int> entry in goal.dictionary)
        {
            
            if (!(tagsInZone.itemCount.ContainsKey(entry.Key) && tagsInZone.itemCount[entry.Key] >= entry.Value))
            {
                Debug.Log("Not enough");
                return;
            }

        }

        if (hasWon == false)
        {
            hasWon = true;
            Debug.Log("WIN");  
            onWin.Invoke();
        }

    }
}