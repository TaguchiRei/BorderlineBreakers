using System;
using UnityEngine;
using Random = UnityEngine.Random;

[CreateAssetMenu(fileName = "DeckDatabase", menuName = "Scriptable Objects/DeckDatabase")]
public class DeckDatabase : ScriptableObject
{
    public CardData[] cards;
}
