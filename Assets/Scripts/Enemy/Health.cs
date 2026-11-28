using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public event Action OnDied;
    public event Action<float> OnDamaged;          // сколько урона реально прошло
    public event Action<float, float> OnChanged;   // current, max (для полоски хп)

    public float Max { get; private set; }
    public float Current;// { get; private set; }
    public bool IsDead { get; private set; }
    public TowerData Killer { get; private set; }
    public float Normalized => Max > 0f ? Current / Max : 0f;

    /// Вызывать при каждом (пере)использовании объекта: полный сброс.
    public void Init(float maxHp)
    {
        Max = maxHp;
        Current = maxHp;
        IsDead = false;
        Killer = null;
        OnChanged?.Invoke(Current, Max);
    }

    public void TakeDamage(DamageInfo info)
    {
        if (IsDead || info.amount <= 0f) return;

        Debug.Log(gameObject.name + "  -" + info.amount + " HP");

        float dealt = Mathf.Min(info.amount, Current);
        Current -= dealt;

        OnDamaged?.Invoke(dealt);
        OnChanged?.Invoke(Current, Max);
        
        if (Current <= 0f) Die(info.source);
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f) return;
        Current = Mathf.Min(Current + amount, Max);
        OnChanged?.Invoke(Current, Max);
    }

    void Die(TowerData killer)
    {
        IsDead = true;
        Current = 0f;
        Killer = killer;
        OnDied?.Invoke();
    }
}
