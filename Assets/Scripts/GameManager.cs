using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
   public static GameManager Instance { get; private set; }
   
   [Header("Player Stats")]
   public int PlayerHealth = 5;
   public int PlayerAttack = 0;
   public int PlayerDefense = 0;
   public int PlayerSpeed = 2;

   public BoardManager BoardManager;
   public PlayerController PlayerController;

   public TurnManager TurnManager { get; private set; }

   private void Awake()
   {
       if (Instance != null)
       {
           Destroy(gameObject);
           return;
       }
       
       Instance = this;
   }
   
   void Start()
   {
       TurnManager = new TurnManager();
       
       BoardManager.Init();
       PlayerController.Spawn(BoardManager, new Vector2Int(1, 1));
   }

   public void LoadScene(string sceneName)
   {
       SceneManager.LoadScene(sceneName);
   }

   public void LoadScene(int sceneIndex)
   {
       SceneManager.LoadScene(sceneIndex);
   }
   void Update()
    {
        if (PlayerHealth <= 0)
        {
            SceneManager.LoadScene("LOSE");
        }
        
    }
}