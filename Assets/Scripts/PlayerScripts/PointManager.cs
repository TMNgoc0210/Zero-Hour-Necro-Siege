using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointManager : MonoBehaviour
{
    private PlayerShoot playerShoot;
    private PlayerMelee playerMelee;

    [SerializeField] private int currentPointAmount;

    private void Awake()
    {
        playerShoot = FindObjectOfType<PlayerShoot>();
        playerMelee = FindObjectOfType<PlayerMelee>();
    }

    private void Start()
    {
        playerShoot.OnHitZombieAction += PlayerShoot_OnHitZombieAction;
        playerMelee.OnMeleeZombieAction += PlayerMelee_OnMeleeZombieAction;
    }

    private void PlayerMelee_OnMeleeZombieAction(object sender, Zombie target)
    {
        if (!target.healthSystem.IsDead())
        {
            currentPointAmount += 40;
        }
        else
        {
            currentPointAmount += 260;
        }
    }

    private void PlayerShoot_OnHitZombieAction(object sender, Zombie target)
    {
        if (!target.healthSystem.IsDead())
        {
            currentPointAmount += 30;
        }
        else
        {
            currentPointAmount += 150;
        }
    }

    public void RemovePoints(int amount)
    {
        currentPointAmount -= amount;
    }

    public int GetCurrentPointAmount()
    {
        return currentPointAmount;
    }
}
