using System;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// This is the class that will handle player health primarily. the damage is handeled through the inspector on unity
/// </summary>
public class PlayerManager : MonoBehaviour, IDamageable
{
    [SerializeField] public Slider PlayerHealthSlider;
    public int PlayerHealthAmount = 20;
    public int MaxHealth = 20;
    private bool _isPlayerDead = false;
    public int PlayerCoinCount = 0;
    public int HealthCost = 1;
    public int GainHealthAmount = 3;
    [SerializeField] public TextMeshProUGUI CoinText;
        
    GameStateManager gamestateManager;
    
    //makes the health amount visible in the game UI
    private void Start()
    {
        gamestateManager = FindFirstObjectByType<GameStateManager>(FindObjectsInactive.Exclude);
        PlayerHealthSlider.value = PlayerHealthAmount;
    }

    #region Coin Functions
    public void PickupCoin(int coinAmount)
    {
        //add it to the player coin count
        PlayerCoinCount += coinAmount;

        if (PlayerCoinCount < 0)
        {
            PlayerCoinCount = 0;
        }
        //update the UI
        UpdateCoinUI();
    }

    public bool SpendCoin(int coinAmount)
    {
        //subtract from the coin amount
        if (PlayerCoinCount < coinAmount)
        {
            return false;
        }

        PlayerCoinCount -= coinAmount;
        //update the ui for the coin amount
        UpdateCoinUI();
        return true;
    }

    public void GainHealth(int healthAmount)
    {
        //add to the text of the player health slider 
        PlayerHealthAmount = Mathf.Min(
            PlayerHealthAmount + healthAmount,
            MaxHealth
        );
        //update the ui
        UpdateHealthUI();
    }
    
    #endregion
    public void TakeDamage(int damage)
    {
        //first, we want to get out of here if we are dead
        if (_isPlayerDead)
        {
            return;
        }
        //since we aren't dead, apply damage
        if (PlayerHealthAmount >= 0)
        {
            PlayerHealthAmount -= damage;
            PlayerHealthSlider.value = PlayerHealthAmount;
        }
        //now, check if we should be dead after taking damage
        if (PlayerHealthAmount <= 0)
        {
            _isPlayerDead = true;
            PlayerHealthAmount = 0;
            Debug.Log("Player Dead");
            gamestateManager.TriggerGameOver();
        }
    }
    
   #region Reset
    public void ResetPlayer()
    {
        PlayerHealthAmount = MaxHealth;  // Reset health to max health
        PlayerCoinCount = 0;             // Reset coins to 0
        _isPlayerDead = false;           // Player is not dead anymore
    }

    // Helper method to update health UI
    public void UpdateHealthUI()
    {
        PlayerHealthSlider.value = PlayerHealthAmount;
    }

    // Helper method to update coin UI
    public void UpdateCoinUI()
    {
        CoinText.text = PlayerCoinCount.ToString();
    }
    
    #endregion
}
