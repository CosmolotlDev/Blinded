using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GatherGame : MonoBehaviour
{

    public StringIntDictionary goal;
    public TagsInZone tagsInZone;

    public UnityEvent onWin;
    private bool hasWon = false;

    public void CheckIfWin()
    {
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