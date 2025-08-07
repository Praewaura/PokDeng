using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class Card
{
    public enum Suit { Hearts, Diamonds, Clubs, Spades }
    public enum Rank { Ace = 1, Two, Three, Four, Five, Six, Seven, Eight, Nine, Ten, Jack, Queen, King }

    public Suit suit;
    public Rank rank;
    public Sprite cardSprite;

    public Card(Suit s, Rank r)
    {
        suit = s;
        rank = r;
    }

    public int GetPokDengValue()
    {
        if (rank >= Rank.Jack) return 0;  // J, Q, K มีค่าเท่ากับ 0
        if (rank == Rank.Ace) return 1;
        return (int)rank;
    }

    public string GetCardName()
    {
        return rank.ToString() + " of " + suit.ToString();
    }
}

public class Gameplay : MonoBehaviour
{
    [Header("UI References")]
    public Button butDeal;
    public Image[] imgCard = new Image[4]; // 0,1 = Player | 2,3 = AI
    public TextMeshProUGUI txtPlayerScore, txtAIScore, txtResult;

    [Header("Card Sprites")]
    public Sprite[] cardSprites = new Sprite[52];
    public Sprite cardBackSprite;

    private List<Card> deck = new List<Card>();
    private List<Card> playerHand = new List<Card>();
    private List<Card> AiHand = new List<Card>();

    private int playerScore, aiScore;

    void Start()
    {
        CreateDeck();
        ShuffleDeck();
        butDeal.onClick.AddListener(DealCards);
        ClearHands();
    }

    void CreateDeck()
    {
        deck.Clear();
        for (int suit = 0; suit < 4; suit++)
        {
            for (int rank = 1; rank <= 13; rank++)
            {
                Card newCard = new Card((Card.Suit)suit, (Card.Rank)rank);
                int spriteIndex = suit * 13 + (rank - 1);
                if (spriteIndex < cardSprites.Length && cardSprites[spriteIndex] != null)
                {
                    newCard.cardSprite = cardSprites[spriteIndex];
                }
                deck.Add(newCard);
            }
        }
    }

    void ShuffleDeck()
    {
        for (int i = 0; i < deck.Count; i++)
        {
            Card temp = deck[i];
            int randomIndex = Random.Range(i, deck.Count);
            deck[i] = deck[randomIndex];
            deck[randomIndex] = temp;
        }
    }

    void ClearHands()
    {
        playerHand.Clear();
        AiHand.Clear();
        txtPlayerScore.text = "";
        txtAIScore.text = "";
        txtResult.text = "";

        // แสดงด้านหลังไพ่ก่อนแจก
        foreach (var img in imgCard)
        {
            img.sprite = cardBackSprite;
        }
    }

    void DealCards()
    {
        ClearHands();

        for (int i = 0; i < 2; i++)
        {
            playerHand.Add(DrawCard());
            AiHand.Add(DrawCard());
        }

        UpdateImages();
        UpdateScore();
        CheckResult();
    }

    Card DrawCard()
    {
        if (deck.Count == 0)
        {
            CreateDeck();
            ShuffleDeck();
        }

        Card drawnCard = deck[0];
        deck.RemoveAt(0);
        return drawnCard;
    }

    void UpdateImages()
    {
        imgCard[0].sprite = playerHand[0].cardSprite;
        imgCard[1].sprite = playerHand[1].cardSprite;
        imgCard[2].sprite = AiHand[0].cardSprite;
        imgCard[3].sprite = AiHand[1].cardSprite;
    }

    void UpdateScore()
    {
        playerScore = playerHand[0].GetPokDengValue() + playerHand[1].GetPokDengValue();
        aiScore = AiHand[0].GetPokDengValue() + AiHand[1].GetPokDengValue();

        playerScore %= 10;
        aiScore %= 10;

        txtPlayerScore.text = "Player: " + playerScore.ToString();
        txtAIScore.text = "AI: " + aiScore.ToString();
    }

    void CheckResult()
    {
        if (playerScore > aiScore)
        {
            txtResult.text = "Player Wins!";
        }
        else if (playerScore < aiScore)
        {
            txtResult.text = "AI Wins!";
        }
        else
        {
            txtResult.text = "It's a Tie!";
        }
    }
}
