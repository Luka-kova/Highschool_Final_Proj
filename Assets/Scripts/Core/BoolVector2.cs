using UnityEngine;

[System.Serializable]
public class BoolVector2
{
    public bool x;
    public bool y;

    public BoolVector2(bool x, bool y)
    {
        this.x = x;
        this.y = y;
    }

    public BoolVector2() : this(false, false) { }

    public static BoolVector2 True() => new BoolVector2(true, true);
    public static BoolVector2 False() => new BoolVector2(false, false);

    public bool Any() => x || y;
    public bool All() => x && y;

    public void ToggleX() => x = !x;
    public void ToggleY() => y = !y;
}
