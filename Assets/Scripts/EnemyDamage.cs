using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public  float CurrentHealth = 100f;
    public void damageEnemy(float damage)
    {
        CurrentHealth -= damage;
        if (CurrentHealth <= 0)
        { 
            Destroy(gameObject);
        }
    }


}
