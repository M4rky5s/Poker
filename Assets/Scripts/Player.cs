using UnityEngine;
using System.Collections.Generic;

public class Player : MonoBehaviour
{
    public List<Card> hand = new List<Card>();
    public string playerName;
    public int chips = 1000;
    public int currentBet = 0;
    public bool hasFolded = false;

    public void ClearHand()
    {
        hand.Clear();
        currentBet = 0;
    }
    public void AddCardToHand(Card card)
    {
        hand.Add(card);
        Debug.Log(playerName + " received: " + card);
    }

    public int Bet(int amount)
    {
        int betAmount = Mathf.Min(amount, chips);
        chips -= betAmount;
        currentBet += betAmount;
        return betAmount;
    }
    public void Fold()
    {
        hasFolded = true;
        Debug.Log(playerName + "has folded");
    }
    public void ResetForNextRound()
    {
        currentBet = 0;
        hasFolded = false;
    }
}