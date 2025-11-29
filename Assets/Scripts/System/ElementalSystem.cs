using UnityEngine;

public enum ElementType
{
    Normal, 
    Earth,  
    Water,  
    Wind,   
    Fire    
}

public static class ElementalSystem
{
    public static float GetDamageMultiplier(ElementType attacker, ElementType defender)
    {
        if (attacker == ElementType.Normal || defender == ElementType.Normal)
        {
            Debug.Log("[Element] Normal vs Element ? x1.0");
            return 1.0f;
        }

        if (attacker == defender)
        {
            Debug.Log("[Element] Same Element ? x1.0");
            return 1.0f;
        }

        if ((attacker == ElementType.Fire && defender == ElementType.Earth) ||
            (attacker == ElementType.Earth && defender == ElementType.Wind) ||
            (attacker == ElementType.Wind && defender == ElementType.Water) ||
            (attacker == ElementType.Water && defender == ElementType.Fire))
        {
            Debug.Log($"<color=green>[Element Advantage]</color> {attacker} > {defender} ? x1.2");
            return 1.2f;
        }

        Debug.Log($"<color=red>[Element Weak]</color> {attacker} < {defender} ? x0.8");
        return 0.8f;
    }
}