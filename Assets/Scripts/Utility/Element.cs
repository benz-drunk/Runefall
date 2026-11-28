using UnityEngine;

public enum Element { Physical, Fire, Ice, Lightning, Poison }

public static class ElementUtil
{
    public static Color GetColor(Element element)
    {
        switch (element)
        {
            case Element.Fire: return new Color(1f, 0.45f, 0.1f);
            case Element.Ice: return new Color(0.5f, 0.85f, 1f);
            case Element.Lightning: return new Color(1f, 0.95f, 0.3f);
            case Element.Poison: return new Color(0.5f, 0.9f, 0.2f);
            default: return Color.white;
        }
    }
}