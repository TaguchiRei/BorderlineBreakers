using System.Collections.Generic;
using UnityEngine;

public class PlacedCard
{
    public int InstanceId;
    public CardData CardData;
    public List<Vector2Int> CoveredPositions;
    public ColorState Owner;
}