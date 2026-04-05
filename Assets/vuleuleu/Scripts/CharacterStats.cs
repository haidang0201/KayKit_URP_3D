// Script này gắn vào NPC (quản lý máu)

using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    public float maxHP = 100f;      // máu tối đa
    public float currentHP;         // máu hiện tại

    void Awake()
    {
        currentHP = maxHP;
    }

    // nhận sát thương
    public void TakeDamage(float damage, string source)
    {
        currentHP -= damage;

        if (currentHP < 0)
            currentHP = 0;

        // debug damage
        Debug.Log(gameObject.name + " -" + damage + " HP từ " + source + " | HP: " + currentHP);
    }

    // trả về % máu
    public float GetHPPercent()
    {
        return currentHP / maxHP;
    }
}