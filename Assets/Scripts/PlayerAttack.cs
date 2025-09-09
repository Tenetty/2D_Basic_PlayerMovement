using System.Collections;
using UnityEngine;

public class PlayerAttack : PlayerBaseState
{
    public float attackRange = 1.5f;
    public float attackDamage = 20f;
    public float attackDuration = 0.2f;

    public PlayerAttack(PlayerStateMachine currentContext) : base(currentContext) { }

    public override void EnterState()
    {
        Debug.Log("Entered Attack State");
        context.playerAnimator.SetBool("IsAttacking", true);
        Attack();
        context.StartCoroutine(EndAttackAfterDelay());
    }

    public override void UpdateState() { }

    public override void ExitState()
    {
        context.playerAnimator.SetBool("IsAttacking", false);
    }

    public override void CheckSwitchStates() { }

    void Attack()
    {
        Vector3 attackOrigin = context.transform.position + new Vector3(1.5f, 2.5f, 0f);

        // -------------------- Changed: only detect enemies on enemyLayer --------------------
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackOrigin, attackRange, context.enemyLayer);

        float minDistance = Mathf.Infinity;
        Collider2D nearestEnemy = null;

        foreach (Collider2D enemy in hitEnemies)
        {
            float distance = Vector3.Distance(context.transform.position, enemy.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearestEnemy = enemy;
            }
        }

        if (nearestEnemy != null)
        {
            EnemyDamage dmg = nearestEnemy.GetComponent<EnemyDamage>();
            if (dmg != null)
            {
                dmg.damageEnemy(attackDamage);
            }
        }
    }

    private IEnumerator EndAttackAfterDelay()
    {
        yield return new WaitForSeconds(attackDuration);
        context.IsAttacking = false;
        context.SetState(context.walkState);
    }
}
