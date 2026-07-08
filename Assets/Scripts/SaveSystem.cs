using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaveSystem : MonoBehaviour
{
    //nececary scripts to call 
    public PlayerManager playerManager;
    public GameManager gameManager;
    public GameObject loadText;

    //create an instance of the save data class
    public SaveData saveData;
    private string json ;
    private string path = "SavePath" ;
    private void Start()
    {
        CheckSave();
    }

    public void CheckSave()
    {
        json = PlayerPrefs.GetString(path);
        if (string.IsNullOrEmpty(json))
        {
            loadText.SetActive(false);
        }
        else
        {
            loadText.SetActive(true);
        } 
    }
    
    //[SerializeField] private TextMeshProUGUI TheText;
    //save
    public void Save()
    {
        //player health
        saveData.CurrentPlayerHealth = playerManager.PlayerHealthAmount;
        //player coins
        saveData.CurrentCoinCount = playerManager.PlayerCoinCount;
        //dialogue index
        saveData.CurrentDialogueIndex = gameManager.CurrentDialogueIndex;
        //serialize it to JSON
        json = JsonUtility.ToJson(saveData);
        PlayerPrefs.SetString(path, json);
    }
    //load
    public void Load()
    {
        //convert JSON to the object
        json = PlayerPrefs.GetString(path);
        if (string.IsNullOrEmpty(json)) return;

        saveData = JsonUtility.FromJson<SaveData>(json);

        // Restore player stats
        playerManager.PlayerHealthAmount = Mathf.Clamp(
            saveData.CurrentPlayerHealth,
            0,
            playerManager.MaxHealth
        );
        playerManager.PlayerCoinCount = Mathf.Max(0, saveData.CurrentCoinCount);

        // Restore story index safely
        gameManager.CurrentDialogueIndex = saveData.CurrentDialogueIndex;

        // Tell GameManager to refresh its dialogue and UI
        gameManager.UpdateCurrentDialogue();
        gameManager.UpdateDialogueDisplay();
        playerManager.UpdateHealthUI();
        playerManager.UpdateCoinUI();
    }

    public void Delete()
    {
        PlayerPrefs.DeleteKey(path);
        saveData = new SaveData();
    }
    
}