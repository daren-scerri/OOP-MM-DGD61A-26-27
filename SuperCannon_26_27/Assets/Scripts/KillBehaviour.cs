using UnityEngine;

public class KillBehaviour : MonoBehaviour, ITakeDamage
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public void ApplyDamage(int hitpoints)
    {
        GameData.Score = GameData.Score + hitpoints;
        Destroy(this.gameObject);
    }
}
