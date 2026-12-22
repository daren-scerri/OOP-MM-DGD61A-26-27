using UnityEngine;
using UnityEngine.UI;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] int startPlayerHealth = 100;

    [SerializeField] Text playerScoreText;

    // public static GameManager Instance { get; private set; }
    
   //Below is hardcoded singleton pattern..overridden by the generic singleton 
   // void Awake()
   // {
   //     if (Instance == null) Instance =this;
   //     else
   //     {
   //         Debug.Log("I am a second gamemanager and i am destroy myself");
   //         Destroy(gameObject);  //second gamemanager destroys itself
   //     }
   // }
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    void Start()
    {
        GameData.PlayerHealth = 100;  //initialize player health
        DisplayScore();
    }

    public void DisplayScore()
    {
        playerScoreText.text = "Score: " + GameData.Score.ToString(); 
    }

}
