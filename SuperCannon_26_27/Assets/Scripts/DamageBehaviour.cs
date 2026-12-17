using UnityEngine;
using System.Collections;

public class DamageBehaviour : MonoBehaviour, ITakeDamage
{
    Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void ApplyDamage(int hitpoints)
    {
        Enemy _enemy = GetComponent<Enemy>();
        _enemy.strength--; 
        StartCoroutine(ApplyDamageEffect());
        if (_enemy.strength <= 0)
        {
            GameData.Score = GameData.Score + hitpoints;
            Destroy(_enemy.gameObject);
        }
        
           }
    // Update is called once per frame
    IEnumerator ApplyDamageEffect()
    {
        SpriteRenderer _spriteRenderer = GetComponent<SpriteRenderer>();
        Color oldcolor = _spriteRenderer.color;
        _spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.5f);  
        _spriteRenderer.color = oldcolor;
    }
}
