using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
/// /// <summary>
/// This class will be the blueprint for how the UI elements interact with eachother. when a button is clicked, new
/// story text will appear, and a new scene is created. this will also house the text components of the UI elements 
/// </summary>
[RequireComponent(typeof(PlayerManager)), RequireComponent(typeof(GameStateManager))]
public class GameManager : MonoBehaviour
{
    //UI elements for TEXT component of the story dialogue and the buttons
    [Header("Dialogue Text")] 
    //UI elements for the button text and the story text
    [SerializeField] private TextMeshProUGUI storyText;
    [SerializeField] private TextMeshProUGUI buttonAText;
    [SerializeField] private TextMeshProUGUI buttonBText;
    [SerializeField] private TextMeshProUGUI buttonCText;
    [Header("Coins")]
    [SerializeField] private Button SpendCoinButton;
    
    //UI elements for the button components of choice buttons (ABC) and continue button
    [Header("Buttons")]
    [SerializeField] private GameObject choiceButtons;
    [SerializeField] private GameObject continueButton;
    //dialogues and other needed scripts to call
    private Dialogue _currentDialogue;
    public int CurrentDialogueIndex = 0;
    private PlayerManager _playerManager;
    private StoryContainer _storyContainer;
    #region SafetyChecks
    private void Start()
    {
        //getting components from other scripts like the player manager(health+damage) and  story
        _playerManager = GetComponent<PlayerManager>();
        if (_playerManager == null)
        {
            Debug.LogError("No player manager found", gameObject);
            return;
        }
        _storyContainer  = GetComponent<StoryContainer>();
        if (_storyContainer == null)
        {
            Debug.LogError("No story container found", gameObject);
            return;
        }
        //safety check to make sure there will be at least one dialogue to begin the story
        if (_storyContainer.Dialogues.Count == 0)
        {
            Debug.LogError("No dialogues in story container");
            return;
        }
    }
    #endregion
    
    //this is my function for when to display choice buttons and when to display continue button
    #region Coin Button Display & Interactable

    private void UpdateSpendCoinButton()
    {
        if (_playerManager.PlayerCoinCount >= _playerManager.HealthCost && _playerManager.PlayerHealthAmount != _playerManager.MaxHealth) 
        {
            SpendCoinButton.interactable = true;
        }
        else
        {
            SpendCoinButton.interactable = false;
        }
    }

    public void UpdateButtonsDisplay(bool isMakingChoice)
    {
        choiceButtons.SetActive(isMakingChoice);
        continueButton.SetActive(!isMakingChoice);

        // Always update coin button interactable
        UpdateSpendCoinButton();
    }
    #endregion

    #region Methods & Display
    
    //these are the UI elements of TEXt that will be updated to the next dialogue option and create a new scene!
    public void BuyHealth()
    {
        if (_playerManager.PlayerHealthAmount >= _playerManager.MaxHealth)
            return;

        bool spentCoins = _playerManager.SpendCoin(_playerManager.HealthCost);

        if (spentCoins)
        {
            _playerManager.GainHealth(_playerManager.GainHealthAmount);
        }

        UpdateButtonsDisplay(_currentDialogue.IsMakingChoice);
    }
    
    public void UpdateDialogueDisplay()
    {
        if (_currentDialogue == null)
        {
            Debug.LogError("No dialogue found", gameObject);
            return;
        }
        storyText.text = _currentDialogue.DialogueText;
        buttonAText.text = _currentDialogue.DialogueOptionA.OptionText;
        buttonBText.text = _currentDialogue.DialogueOptionB.OptionText;
        buttonCText.text = _currentDialogue.DialogueOptionC.OptionText;
        
        UpdateButtonsDisplay(_currentDialogue.IsMakingChoice);
    }
    //these are the events that I want to happen when a player clicks on ButtonA
    public void OnButtonAPressed()
    {
        if (_currentDialogue == null) return; // SAFETY CHECK

        IDamageable dmg = _playerManager as IDamageable;
        if (dmg != null)
        {
            dmg.TakeDamage(_currentDialogue.DialogueOptionA.Damage);
        }

        _playerManager.PickupCoin(_currentDialogue.DialogueOptionA.GainCoin);
        AdvanceDialogue();
        UpdateDialogueDisplay();
    }
    
    //these are the events that I want to happen when a player clicks on ButtonB
    public void OnButtonBPressed()
    {
        if (_currentDialogue == null) return; // SAFETY CHECK

        IDamageable dmg = _playerManager as IDamageable;
        if (dmg != null)
        {
            dmg.TakeDamage(_currentDialogue.DialogueOptionB.Damage);
        }

        _playerManager.PickupCoin(_currentDialogue.DialogueOptionB.GainCoin);
        AdvanceDialogue();
        UpdateDialogueDisplay();
    }
    //these are the events that I want to happen when a player clicks on ButtonC
    public void OnButtonCPressed()
    {
        if (_currentDialogue == null) return; // SAFETY CHECK

        IDamageable dmg = _playerManager as IDamageable;
        if (dmg != null)
        {
            dmg.TakeDamage(_currentDialogue.DialogueOptionC.Damage);
        }

        _playerManager.PickupCoin(_currentDialogue.DialogueOptionC.GainCoin);
        AdvanceDialogue();
        UpdateDialogueDisplay();
    }
    //these are the events that I want to happen when a player clicks on ContinueButton
    public void OnContinueButtonPressed()
    {
        if (_currentDialogue == null) return; // SAFETY CHECK
        
        AdvanceDialogue();
        UpdateDialogueDisplay();
    }
    //This is how I want to take care of when I reach the end of ALL of my dialogues within the story container
    private void AdvanceDialogue()
    {
        CurrentDialogueIndex++;
        if (CurrentDialogueIndex >= _storyContainer.Dialogues.Count)
        {
            Debug.Log("Story Over");
            
            //trigger GameOver 
            GameStateManager gameStateManager = FindFirstObjectByType<GameStateManager>(FindObjectsInactive.Exclude);
            gameStateManager?.TriggerGameOver();
        }
        else
        {
            _currentDialogue = _storyContainer.Dialogues[CurrentDialogueIndex];
            
        }
    }
    public bool IsStoryDoneFunc() //checks if the story is done and triggers the game in the GameStateManager
    {
        return CurrentDialogueIndex >= _storyContainer.Dialogues.Count;
    }

    public void ResetStory() //the elements that need to be reset to a specific condition when the game is reset to start
    {
        if (_storyContainer.Dialogues == null || _storyContainer.Dialogues.Count == 0)
        {
            Debug.LogError("No dialogues to reset!");
            return;
        }
        // Reset the current dialogue index to the start 
        CurrentDialogueIndex = 0;
    
        // Set the current dialogue to the first dialogue in the story
        _currentDialogue = _storyContainer.Dialogues[CurrentDialogueIndex];
    }

    public void UpdateCurrentDialogue()
    {
        _currentDialogue  = _storyContainer.Dialogues[CurrentDialogueIndex];
    }
    #endregion
}

