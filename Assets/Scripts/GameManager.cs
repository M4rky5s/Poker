using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class GameManager : MonoBehaviour
{
    private bool isPlayer1SmallBlind = true;
    public int smallBlindAmount = 10;
    public int bigBlindAmount = 20;

    int currentRound = 0;
    int checkCount = 0;
    public int currentBet = 0;
    public Slider betSlider;
    public TextMeshProUGUI betAmountText;
    public Deck deck;
    public Sprite cardBack;
    public Player player1;
    public Player player2;
    public TextMeshProUGUI potText;
    private int potAmount = 0;
    public Image player1Card1;
    public Image player1Card2;
    public Image player2Card1;
    public Image player2Card2;

    public TextMeshProUGUI player1Name;
    public TextMeshProUGUI player2Name;

    public Image[] communityCards;

    public Sprite[] cardSprites;

    void Start()
    {
        StartGame();
    }

    void StartGame()
    {
        player1.chips = 1000;
        player2.chips = 1000;

        player1Name.text = "Player1: " + player1.chips + " Chips";
        player2Name.text = "Player2: " + player2.chips + " Chips";

        StartNewRound();
    }

    void UpdatePlayerHands()
    {
        if (player1.hand.Count > 0)
            player1Card1.sprite = cardSprites[GetCardIndex(player1.hand[0])];
        else
            player1Card1.sprite = cardBack;

        if (player1.hand.Count > 1)
            player1Card2.sprite = cardSprites[GetCardIndex(player1.hand[1])];
        else
            player1Card2.sprite = cardBack;

        // PLAYER 2
        if (player2.hand.Count > 0)
            player2Card1.sprite = cardSprites[GetCardIndex(player2.hand[0])];
        else
            player2Card1.sprite = cardBack;

        if (player2.hand.Count > 1)
            player2Card2.sprite = cardSprites[GetCardIndex(player2.hand[1])];
        else
            player2Card2.sprite = cardBack;

        player1Name.text = "Player1: " + player1.chips + "Chips";
        player2Name.text = "Player2: " + player2.chips + "Chips";

        UpdatePlayerChipsUI();
    }

    public void ShowFlop()
    {
        for (int i = 0; i < 3; i++)
        {
            communityCards[i].sprite = cardSprites[GetCardIndex(deck.communityCards[i])];
        }
    }

    public void ShowTurn()
    {
        communityCards[3].sprite = cardSprites[GetCardIndex(deck.communityCards[3])];
    }

    public void ShowRiver()
    {
        communityCards[4].sprite = cardSprites[GetCardIndex(deck.communityCards[4])];
    }

    int GetCardIndex(Card card)
    {
        int suitOffset = 0;
        switch (card.suit)
        {
            case Suit.Spades: suitOffset = 0; break;
            case Suit.Hearts: suitOffset = 13; break;
            case Suit.Diamonds: suitOffset = 26; break;
            case Suit.Clubs: suitOffset = 39; break;
        }
        return suitOffset + ((int)card.rank - 1);
    }

    public void PlayerCheck()
    {
        Debug.Log("Player1 checks.");
        checkCount++;
        if (checkCount == 1)
        {
            AIAction();
        }

        if (checkCount >= 2)
        {
            checkCount = 0;
            RevealNextCommunityCard();
        }
    }

    public void PlayerBet()
    {
        int betAmount = Mathf.RoundToInt(betSlider.value); ;

        if (player1.chips >= betAmount)
        {
            player1.Bet(betAmount);
            currentBet += betAmount;
            potAmount += betAmount;

            Debug.Log($"Player1 bets ${betAmount}");
            UpdatePotUI();
            UpdatePlayerChipsUI();
            UpdateBetSlider();

            if (player1.chips == 0)
            {
                StartCoroutine(AIRespondToBet());
                return;
            }

            StartCoroutine(AIRespondToBet());
        }
        else
        {
            Debug.Log("Not enough chips to bet.");
        }
    }

    public void PlayerCall()
    {
        int callAmount = currentBet - player1.currentBet;

        if (player1.chips >= callAmount)
        {
            player1.Bet(callAmount);
            potAmount += callAmount;
            Debug.Log($"Player1 calls with ${callAmount}");
        }
        else
        {
            int allInAmount = player1.chips;
            player1.Bet(allInAmount);
            potAmount += allInAmount;
            Debug.Log($"Player1 goes all-in with ${allInAmount}");
        }

        UpdatePotUI();
        UpdatePlayerChipsUI();
        UpdateBetSlider();

        if (player1.chips == 0 || player2.chips == 0)
        {
            StartCoroutine(RevealAllCommunityCardsSequentially());
        }
        else
        {
            RevealNextCommunityCard();
        }
    }
    public void PlayerRaise()
    {
        Debug.Log("Player1 Raise.");
        checkCount++;

        if (checkCount == 1)
        {
            AIAction();
        }

        if (checkCount >= 2)
        {
            checkCount = 0;
            RevealNextCommunityCard();
        }
    }
    public void PlayerFold()
    {
        Debug.Log("Player1 folds.");

        player1Card1.sprite = cardBack;
        player1Card2.sprite = cardBack;
        player1Card1.color = new Color(1, 1, 1, 1f);
        player1Card2.color = new Color(1, 1, 1, 1f);

        Debug.Log("Player1 has folded. Player2 wins by default.");
        player2.chips += potAmount;
        UpdatePlayerChipsUI();

        StartCoroutine(DelayedStartNewRound());
    }

    void RevealNextCommunityCard()
    {
        if (currentRound == 0) // Flop
        {
            for (int i = 0; i < 3; i++)
            {
                communityCards[i].sprite = cardSprites[GetCardIndex(deck.communityCards[i])];
                communityCards[i].color = Color.white;
            }
            Debug.Log("Flop revealed.");
        }
        else if (currentRound == 1) // Turn
        {
            communityCards[3].sprite = cardSprites[GetCardIndex(deck.communityCards[3])];
            communityCards[3].color = Color.white;
            Debug.Log("Turn revealed.");
        }
        else if (currentRound == 2) // River
        {
            communityCards[4].sprite = cardSprites[GetCardIndex(deck.communityCards[4])];
            communityCards[4].color = Color.white;
            Debug.Log("River revealed.");
        }
        else if (currentRound == 3)
        {
            CompareHands();
            return;
        }

        currentRound++;
    }

    public void AIAction()
    {
        int action = Random.Range(0, 2); // 0 = Check, 1 = Call, 2 = Raise

        if (currentBet == 0)
        {
            Debug.Log("AI checks.");
            checkCount++;
        }
        else
        {
            Debug.Log("AI calls.");
            int callAmount = currentBet - player2.currentBet;
            if (player2.chips >= callAmount)
            {
                player2.Bet(callAmount);
                potAmount += callAmount;
                UpdatePotUI();
                UpdatePlayerChipsUI();
            }
            else
            {
                int allInAmount = player2.chips;
                player2.Bet(allInAmount);
                potAmount += allInAmount;
                UpdatePotUI();
                UpdatePlayerChipsUI();
            }

            if (player1.chips == 0 || player2.chips == 0)
            {
                AutoRevealAllCommunityCards();
                return;
            }

            checkCount++;
        }

        if (checkCount >= 2)
        {
            checkCount = 0;
            RevealNextCommunityCard();
        }
    }
    public void OnSliderValueChanged()
    {
        int amount = Mathf.RoundToInt(betSlider.value);
        betAmountText.text = "$" + amount.ToString();
    }

    void CompareHands()
    {
        var p1 = PokerHandEvaluator.Evaluate(player1.hand, deck.communityCards);
        var p2 = PokerHandEvaluator.Evaluate(player2.hand, deck.communityCards);

        Debug.Log("Player1 full hand: " + string.Join(", ", player1.hand.Select(c => c.rank)));
        Debug.Log("Player2 full hand: " + string.Join(", ", player2.hand.Select(c => c.rank)));
        Debug.Log("Community cards: " + string.Join(", ", deck.communityCards.Select(c => c.rank)));

        Debug.Log("Player1 evaluated ranks: " + string.Join(", ", p1.RelevantRanks));
        Debug.Log("Player2 evaluated ranks: " + string.Join(", ", p2.RelevantRanks));

        int p1Bet = player1.currentBet;
        int p2Bet = player2.currentBet;
        int totalPot = p1Bet + p2Bet;
        int minBet = Mathf.Min(p1Bet, p2Bet);
        int surplus = Mathf.Abs(p1Bet - p2Bet);

        if (p1.Rank > p2.Rank)
        {
            player1.chips += minBet * 2;
            if (p1Bet > p2Bet) player1.chips += surplus;

            Debug.Log("Player1 wins! " + p1.Rank);
        }
        else if (p1.Rank < p2.Rank)
        {
            player2.chips += minBet * 2;
            if (p2Bet > p1Bet) player2.chips += surplus;

            Debug.Log("Player2 wins! " + p2.Rank);
        }
        else
        {
            for (int i = 0; i < Mathf.Min(p1.RelevantRanks.Count, p2.RelevantRanks.Count); i++)
            {
                int rank1 = p1.RelevantRanks[i];
                int rank2 = p2.RelevantRanks[i];

                if (rank1 > rank2)
                {
                    player1.chips += minBet * 2;
                    if (p1Bet > p2Bet) player1.chips += surplus;

                    Debug.Log($"Player1 wins with the kicker {rank1}");
                    UpdatePlayerChipsUI();
                    StartCoroutine(WaitAndStartNextRound());
                    return;
                }
                else if (rank2 > rank1)
                {
                    player2.chips += minBet * 2;
                    if (p2Bet > p1Bet) player2.chips += surplus;

                    Debug.Log($"Player2 wins with the kicker {rank2}");
                    UpdatePlayerChipsUI();
                    StartCoroutine(WaitAndStartNextRound());
                    return;
                }
            }

            // Tie – padalinti tik tą sumą, kurią abu pastatė
            player1.chips += minBet;
            player2.chips += minBet;

            if (p1Bet > p2Bet) player1.chips += surplus;
            else if (p2Bet > p1Bet) player2.chips += surplus;

            Debug.Log("It's a tie!");
        }

        UpdatePlayerChipsUI();
        StartCoroutine(WaitAndStartNextRound());

    }
    void StartNewRound()
    {
        
        if (player1.chips <= 0)
        {
            Debug.Log("Player2 wins the game! Player1 has no chips left.");
            return;
        }
        if (player2.chips <= 0)
        {
            Debug.Log("Player1 wins the game! Player2 has no chips left.");
            return;
        }

        currentRound = 0;
        checkCount = 0;
        currentBet = 0;
        potAmount = 0;

        deck.CreateDeck();
        deck.ShuffleDeck();

        player1.ClearHand();
        player2.ClearHand();

        player1.AddCardToHand(deck.DrawCard());
        player1.AddCardToHand(deck.DrawCard());

        player2.AddCardToHand(deck.DrawCard());
        player2.AddCardToHand(deck.DrawCard());

        deck.DealCommunityCards();

        for (int i = 0; i < communityCards.Length; i++)
        {
            communityCards[i].sprite = null;
            communityCards[i].color = new Color(1, 1, 1, 0);
        }

        if (isPlayer1SmallBlind)
        {
            int sb = Mathf.Min(smallBlindAmount, player1.chips);
            int bb = Mathf.Min(bigBlindAmount, player2.chips);

            player1.Bet(sb);
            player2.Bet(bb);

            player1.currentBet = sb;
            player2.currentBet = bb;

            potAmount += sb + bb;
            currentBet = bb;
        }
        else
        {
            int sb = Mathf.Min(smallBlindAmount, player2.chips);
            int bb = Mathf.Min(bigBlindAmount, player1.chips);

            player2.Bet(sb);
            player1.Bet(bb);

            player2.currentBet = sb;
            player1.currentBet = bb;

            potAmount += sb + bb;
            currentBet = bb;
        }

        UpdatePotUI();
        UpdatePlayerHands();
        UpdatePlayerChipsUI();
        UpdateBetSlider();

        isPlayer1SmallBlind = !isPlayer1SmallBlind;
    }

    IEnumerator WaitAndStartNextRound()
    {
        yield return new WaitForSeconds(3f);
        if (player1.chips > 0 && player2.chips > 0)
        {
            StartNewRound();
        }
        else
        {
            Debug.Log(player1.chips <= 0 ? "Player2 wins the game!" : "Player1 wins the game!");
        }
    }
    IEnumerator AIRespondToBet()
    {
        yield return new WaitForSeconds(1f);

        Card c1 = player2.hand[0];
        Card c2 = player2.hand[1];

        int rank1 = (int)c1.rank;
        int rank2 = (int)c2.rank;

        int callAmount = currentBet - player2.currentBet;

        bool isPair = c1.rank == c2.rank;
        bool isHighCard = rank1 >= 11 || rank2 >= 11;
        bool isBothHigh = rank1 >= 10 && rank2 >= 10;

        Debug.Log($"AI cards: {c1.rank} of {c1.suit}, {c2.rank} of {c2.suit}");
        Debug.Log($"Pair: {isPair}, HighCard: {isHighCard}, BothHigh: {isBothHigh}");

        if (callAmount <= 0)
        {
            Debug.Log("AI checks (no bet to call)");
            RevealNextCommunityCard();
            yield break;
        }

        if (isPair || isBothHigh)
            {
                // Raise jei stipru
                int raiseAmount = Mathf.Min(player2.chips, currentBet + 50);
                player2.Bet(raiseAmount);
                potAmount += raiseAmount;
                currentBet = raiseAmount;

                Debug.Log($"AI raises to ${raiseAmount} (strong hand)");
                UpdatePotUI();
                UpdatePlayerChipsUI();
                UpdateBetSlider();

                yield break;
            }
            else if (isHighCard)
            {
                // Call jei vidutiniškai stipru
                if (player2.chips >= callAmount)
                {
                    player2.Bet(callAmount);
                    potAmount += callAmount;

                    Debug.Log($"AI calls with ${callAmount} (decent hand)");
                }
                else
                {
                    int allInAmount = player2.chips;
                    player2.Bet(allInAmount);
                    potAmount += allInAmount;
                    Debug.Log($"AI goes all-in with ${allInAmount} (can't fully call)");
                }
            }
            else
            {
                // Fold jei silpna ranka
                Debug.Log("AI folds (weak hand)");
                player1.chips += potAmount;
                potAmount = 0;
                UpdatePlayerChipsUI();
                UpdateBetSlider();
                StartCoroutine(DelayedStartNewRound());
                yield break;
            }

        UpdatePotUI();
        UpdatePlayerChipsUI();
        UpdateBetSlider();

        if (player1.chips == 0 || player2.chips == 0)
        {
            yield return StartCoroutine(RevealAllCommunityCardsSequentially());
        }
        else
        {
            RevealNextCommunityCard();
        }
    }
    IEnumerator DelayedStartNewRound()
    {
        yield return new WaitForSeconds(2f);
        StartNewRound();
    }
    private void UpdatePotUI()
    {
        potText.text = "Pot: $" + potAmount.ToString();
    }
    private void UpdatePlayerChipsUI()
    {
        player1Name.text = "Player1: " + player1.chips + " Chips";
        player2Name.text = "Player2: " + player2.chips + " Chips";
        UpdateBetSlider();
    }
    void UpdateBetSlider()
    {
        betSlider.minValue = 10;
        betSlider.maxValue = player1.chips;
        betSlider.value = Mathf.Clamp(betSlider.value, 10, player1.chips);
        OnSliderValueChanged();
    }
    void AutoRevealAllCommunityCards()
    {
        for (int i = currentRound; i < 3; i++)
        {
            RevealNextCommunityCard();
        }
    }
    IEnumerator RevealAllCommunityCardsSequentially()
    {
        yield return new WaitForSeconds(1f);
        ShowFlop();

        yield return new WaitForSeconds(1f);
        ShowTurn();

        yield return new WaitForSeconds(1f);
        ShowRiver();

        yield return new WaitForSeconds(1f);
        CompareHands();
    }
}
