using System;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    // [SerializeField] private float value;
    public static event Action<bool> CollectObstacle;
    [SerializeField] private float dealDamage = 2;
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            CollectObstacle?.Invoke(true);
            PlayerHealth.Instance.onHit(dealDamage);
            // GameManager.Instance.ChangeState(GameState.GameOver);
            PoolManager.Instance.Release(gameObject);
        }
    }
}
