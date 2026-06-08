using UnityEngine;
using TMPro;
using System;
public class UpdateText : MonoBehaviour
{
    [SerializeField] private TMP_Text AttackStats;
    [SerializeField] private TMP_Text HealthStats;
    [SerializeField] private TMP_Text DefenseStats;
    [SerializeField] private TMP_Text SpeedStats;

    public GameManager gameManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        AttackStats.text = Convert.ToString(gameManager.PlayerAttack);
        HealthStats.text = Convert.ToString(gameManager.PlayerHealth);
        DefenseStats.text = Convert.ToString(gameManager.PlayerDefense);
        SpeedStats.text = Convert.ToString(gameManager.PlayerSpeed);
    }
}
