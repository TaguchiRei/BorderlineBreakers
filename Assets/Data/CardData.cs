using System;
using UnityEngine;

[CreateAssetMenu(fileName = "CardData", menuName = "Scriptable Objects/CardData")]
public class CardData : ScriptableObject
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
