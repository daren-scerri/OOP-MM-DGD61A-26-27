using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] int startPlayerHealth = 100;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameData.PlayerHealth = 100;  //initialize player health
    }

}
