using System;
using UnityEngine;
using Object = System.Object;

[CreateAssetMenu(fileName = "CardDatabase", menuName = "Scriptable Objects/CardDatabase")]
public class CardDatabase : ScriptableObject
{
    [SerializeField]
    public Card[] cards;
    
    public Card GetCardByName(string name)
    {
        foreach (var card in cards)
        {
            if (card.CardName == name)
                return card;
        }
        return null;
    }
    
    public Card GetCardByRandom()
    {
        if (cards.Length == 0)
            return null;
        
        int index = UnityEngine.Random.Range(0, cards.Length);
        return cards[index];
    }
}

[Serializable]
public class Card
{
    public string CardName;
    public Sprite CardDesign;
    public BoolGrid grid;
}

[Serializable]
public class BoolGrid
{
    public int width;
    public int height;
    public bool[] data;

    public void Init(int w, int h)
    {
        width = w;
        height = h;
        data = new bool[w * h];
    }

    public bool Get(int x, int y)
    {
        return data[y * width + x];
    }

    public void Set(int x, int y, bool value)
    {
        data[y * width + x] = value;
    }
}
