using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CodeColor : MonoBehaviour {

    public enum Suit
    {
        CLOVER,
        DIAMOND,
        HEART,
        SPADE,
    }

    public enum Rank
    {
        R_2 = 2,
        R_3 = 3,
        R_4 = 4,
        R_5 = 5,
        R_6 = 6,
        R_7 = 7,
        R_8 = 8,
        R_9 = 9,
        R_10 = 10,
        R_J = 11,
        R_Q = 12,
        R_K = 13,
        R_A = 14,
    }

    [System.Serializable]
    public struct CardSprite
    {
        public Suit suit;
        public Rank rank;
        public Sprite sprite;
    }
    
    public CardSprite[] cardSprites;

    public Dictionary<string, Sprite> cardSpriteDict;

    private Suit currentSuit;
    private Rank currentRank;

    public Suit getSuit
    {
        get { return currentSuit; }
    }

    public Rank getRank
    {
        get { return currentRank; }
    }

    public int getRankValue
    {
        get { return (int)currentRank; }
    }

    private SpriteRenderer spriteCompent;
    private Transform codeTransform;

    public float spriteScale = 1.0f;

    private void Awake()
    {
        codeTransform = transform.Find("code");
        if (codeTransform != null)
        {
            spriteCompent = codeTransform.GetComponent<SpriteRenderer>();
        }

        if (spriteCompent == null)
        {
            spriteCompent = GetComponent<SpriteRenderer>();
        }

        cardSpriteDict = new Dictionary<string, Sprite>();

        for (int i = 0; i < cardSprites.Length; i++)
        {
            string key = GetCardKey(cardSprites[i].suit, cardSprites[i].rank);
            if (!cardSpriteDict.ContainsKey(key))
            {
                cardSpriteDict.Add(key, cardSprites[i].sprite);
            }
        }
    }

    private void Start()
    {
        AdjustSpriteSize();
    }

    public void AdjustSpriteSize()
    {
        if (spriteCompent != null && codeTransform != null)
        {
            if (spriteCompent.sprite != null)
            {
                float targetSize = 1.0f;
                float spriteWidth = spriteCompent.sprite.bounds.size.x;
                float spriteHeight = spriteCompent.sprite.bounds.size.y;
                
                float scaleX = targetSize / spriteWidth;
                float scaleY = targetSize / spriteHeight;
                
                float scale = Mathf.Max(scaleX, scaleY) * spriteScale;
                
                codeTransform.localScale = new Vector3(scale, scale, 1f);
            }
        }
    }

    private string GetCardKey(Suit suit, Rank rank)
    {
        return suit.ToString() + "_" + rank.ToString();
    }

    private string GetSuitName(Suit suit)
    {
        switch (suit)
        {
            case Suit.CLOVER:
                return "Clover";
            case Suit.DIAMOND:
                return "Diamond";
            case Suit.HEART:
                return "Heart";
            case Suit.SPADE:
                return "Spade";
            default:
                return "Clover";
        }
    }

    private string GetRankName(Rank rank)
    {
        switch (rank)
        {
            case Rank.R_2:
                return "2";
            case Rank.R_3:
                return "3";
            case Rank.R_4:
                return "4";
            case Rank.R_5:
                return "5";
            case Rank.R_6:
                return "6";
            case Rank.R_7:
                return "7";
            case Rank.R_8:
                return "8";
            case Rank.R_9:
                return "9";
            case Rank.R_10:
                return "10";
            case Rank.R_J:
                return "J";
            case Rank.R_Q:
                return "Q";
            case Rank.R_K:
                return "K";
            case Rank.R_A:
                return "A";
            default:
                return "2";
        }
    }

    public void SetCard(Suit suit, Rank rank)
    {
        currentSuit = suit;
        currentRank = rank;

        string key = GetCardKey(suit, rank);
        if (cardSpriteDict.ContainsKey(key))
        {
            spriteCompent.sprite = cardSpriteDict[key];
            AdjustSpriteSize();
        }
        else
        {
            string suitName = GetSuitName(suit);
            string rankName = GetRankName(rank);
            Debug.LogWarning("Card sprite not found: " + suitName + "-" + rankName);
        }
    }

    public void SetRandomCard()
    {
        Suit[] suits = (Suit[])System.Enum.GetValues(typeof(Suit));
        Rank[] ranks = (Rank[])System.Enum.GetValues(typeof(Rank));
        
        int suitIndex = Random.Range(0, suits.Length);
        int rankIndex = Random.Range(0, ranks.Length);
        
        SetCard(suits[suitIndex], ranks[rankIndex]);
    }

    public void CycleCard()
    {
        Rank[] ranks = (Rank[])System.Enum.GetValues(typeof(Rank));
        int currentRankIndex = System.Array.IndexOf(ranks, currentRank);
        
        currentRankIndex = (currentRankIndex + 1) % ranks.Length;
        
        if (currentRankIndex == 0)
        {
            Suit[] suits = (Suit[])System.Enum.GetValues(typeof(Suit));
            int currentSuitIndex = System.Array.IndexOf(suits, currentSuit);
            currentSuitIndex = (currentSuitIndex + 1) % suits.Length;
            currentSuit = suits[currentSuitIndex];
        }
        
        currentRank = ranks[currentRankIndex];
        SetCard(currentSuit, currentRank);
    }

    public void SetRainbowSprite(Sprite rainbowSprite)
    {
        if (rainbowSprite != null && spriteCompent != null)
        {
            spriteCompent.sprite = rainbowSprite;
            AdjustSpriteSize();
        }
    }
}
