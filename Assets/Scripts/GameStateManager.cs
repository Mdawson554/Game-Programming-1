using UnityEngine;
/// <summary>
/// Manages the overall game state and transitions between different game phases.
/// Handles user input for starting, playing, pausing and ending the game.
/// </summary>
public class GameStateManager : MonoBehaviour
{
   
    //Game State Menus
    [SerializeField] private GameObject startMenu;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject gameOverMenu;
    
    //necessary scripts I need to use (knowing the player health + if the story is done)
    public PlayerManager playerManager;
    public GameManager gameManager;
    public SaveSystem saveSystem;
    
    //my game states for the game
    private enum GameState
    {
        Start,
        Playing,
        Paused,
        GameOver
    }
    private GameState _currentGameState = GameState.Start;
    #region Unity Functions

    private void Start()
    {
      SetupGame();
    }

    private void Update()
    {
        switch (_currentGameState)
        {
            case GameState.Start: //start will begin playing
                HandlePlayInput();
                break;

            case GameState.Playing: //playing will always check to see if the player s dead or if the story is over
                CheckGameInput();
                HandlePauseInput();
                break;

            case GameState.Paused: //will pause the game until esc is pressed
                HandlePauseInput();
                HandleSaveInput();
                break;

            case GameState.GameOver: //will handle if the player dies or the story is over. 
                HandleRestartInput();
                break;
        }
    }
    
    #endregion

    #region Methods
    private void SetupGame()
    {
        _currentGameState = GameState.Start;
        //setting the menus based on the state of the game
        startMenu.SetActive(true); 
        pauseMenu.SetActive(false);
        gameOverMenu.SetActive(false);
        Time.timeScale = 1f;
    }

    private void StartGame()
    {
        gameManager.UpdateCurrentDialogue();
        gameManager.UpdateDialogueDisplay();
        playerManager.UpdateHealthUI();
        playerManager.UpdateCoinUI();
    }
    
    private void HandlePlayInput()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
           
            _currentGameState = GameState.Playing;
            
            startMenu.SetActive(false);
            pauseMenu.SetActive(false);
            gameOverMenu.SetActive(false);
           
            StartGame();
            
            Debug.Log("=== Now Playing ===");
            Debug.Log("Press ESC to pause");
        }

        if (Input.GetKeyDown(KeyCode.L))
        {
            _currentGameState = GameState.Playing;
            
            startMenu.SetActive(false);
            pauseMenu.SetActive(false);
            gameOverMenu.SetActive(false);

            saveSystem.Load();
            StartGame();   
        }
    }
    private void CheckGameInput()
    {
        // Check both conditions of the player health and if the story is over to know when to TriggerGameOver
        if (playerManager.PlayerHealthAmount <= 0 || gameManager.IsStoryDoneFunc())
        {
            TriggerGameOver();
            Debug.Log($"Health: {playerManager.PlayerHealthAmount}, StoryDone: {gameManager.IsStoryDoneFunc()}");
        }
    }
    public void TriggerGameOver()
    {
        _currentGameState = GameState.GameOver;
        gameOverMenu.SetActive(true);
        Debug.Log("=== GAME OVER ===");
        Debug.Log("Press R to restart");

        // Optional: Freeze time if desired
        // Time.timeScale = 0f;
    }
    
    private void HandleRestartInput()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Debug.Log("=== RESTART ===");
            //reset game player health to max  and coin amount to 0 
            playerManager.ResetPlayer();
            //dialogue index back to 0
            gameManager.ResetStory();
            //delete the last save data 
            saveSystem.Delete();
            saveSystem.CheckSave();
            
            startMenu.SetActive(true);
            pauseMenu.SetActive(false);
            gameOverMenu.SetActive(false);
            
            _currentGameState = GameState.Start;
        }
    }
    private void HandlePauseInput()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (_currentGameState == GameState.Playing)
            {
                PauseGame();
            }
            else if (_currentGameState == GameState.Paused)
            {
                ResumeGame();
            }
        }
    }

    private void HandleSaveInput()
    {
        
        if (Input.GetKeyDown(KeyCode.S))
        {
            saveSystem.Save();
        }
    }
    private void PauseGame()
    {
        pauseMenu.SetActive(true);
        _currentGameState = GameState.Paused;
        Time.timeScale = 0f;
        Debug.Log("=== PAUSED ===");
        Debug.Log("Press ESC to resume");
    }
    private void ResumeGame()
    {
        _currentGameState = GameState.Playing;
        Time.timeScale = 1f;
        pauseMenu.SetActive(false);
        Debug.Log("=== RESUMED ===");
    }
    #endregion
    
}
