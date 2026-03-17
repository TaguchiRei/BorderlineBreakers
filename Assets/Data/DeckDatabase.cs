using System;
using UnityEngine;
using Random = UnityEngine.Random;

[CreateAssetMenu(fileName = "DeckDatabase", menuName = "Scriptable Objects/DeckDatabase")]
public class DeckDatabase : ScriptableObject
{
    [SerializeField]
    private Deck[] deckTemplates;
    
    public Deck GetDeckTemplateByName(string name)
    {
        foreach (var deckTemplate in deckTemplates)
        {
            if (deckTemplate.Name == name)
            {
                return deckTemplate;
            }
        }
        Debug.LogWarning($"DeckTemplate '{name}' が見つかりませんでした。");
        return null;
    }
    
    public Deck GetRandomDeckTemplate()
    {
        if (deckTemplates.Length == 0)
        {
            Debug.LogWarning("DeckTemplateが1つも存在しません。");
            return null;
        }
        int randomIndex = Random.Range(0, deckTemplates.Length);
        return deckTemplates[randomIndex];
    }
    
    public Deck[] GetAllDeckTemplates()
    {
        return deckTemplates;
    }
}

[Serializable]
public class Deck
{
    public string Name;
    public CardData[] cards;
}
