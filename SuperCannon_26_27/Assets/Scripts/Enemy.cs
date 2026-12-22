using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public interface ITakeDamage
{
    public void ApplyDamage(int hitpoints);
}


public class Enemy : MonoBehaviour
{
    public int strength;
    public int hitpoints;
    public float speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name.Contains("PlayerBase"))
        {
            EnemyWins();
        }

        if (other.gameObject.name.Contains("Bullet"))
        {
            GameManager.Instance.DisplayScore();
            GetComponent<ITakeDamage>().ApplyDamage(hitpoints);
        }
    }

    private void EnemyWins()
    {
        GameData.PlayerHealth--;
        Debug.Log("Player health: " + GameData.PlayerHealth.ToString());
        Destroy(this.gameObject);
    }

}
