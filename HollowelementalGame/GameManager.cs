using UnityEngine;
using System.Collections.Generic;
using System.IO;

[System.Serializable]
public class GameData
{
    public Vector3 playerPosition;
    public int currentHealth;
    public int maxHealth;
    public string currentScene;
    public List<string> unlockedAbilities = new List<string>();
    public List<string> visitedRooms = new List<string>();
    public List<string> collectedItems = new List<string>();
    public Dictionary<string, bool> gameFlags = new Dictionary<string, bool>();
    public float playtime;
    
    public GameData()
    {
        playerPosition = Vector3.zero;
        currentHealth = 100;
        maxHealth = 100;
        currentScene = "StartingArea";
        unlockedAbilities = new List<string>();
        visitedRooms = new List<string>();
        collectedItems = new List<string>();
        gameFlags = new Dictionary<string, bool>();
        playtime = 0f;
    }
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    [Header("Game State")]
    public GameData currentGameData;
    public PlayerController player;
    
    [Header("Progression")]
    public List<string> availableAbilities = new List<string> { "dash", "doublejump", "walljump" };
    
    private string saveFilePath;
    private float sessionStartTime;
    
    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeGame();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        sessionStartTime = Time.time;
        
        // Find player if not assigned
        if (player == null)
        {
            player = FindObjectOfType<PlayerController>();
        }
        
        LoadGame();
    }
    
    void Update()
    {
        // Update playtime
        if (currentGameData != null)
        {
            currentGameData.playtime += Time.deltaTime;
        }
        
        // Quick save/load for testing
        if (Input.GetKeyDown(KeyCode.F5))
        {
            SaveGame();
            Debug.Log("Game Saved!");
        }
        
        if (Input.GetKeyDown(KeyCode.F9))
        {
            LoadGame();
            Debug.Log("Game Loaded!");
        }
    }
    
    void InitializeGame()
    {
        // Set up save file path
        saveFilePath = Path.Combine(Application.persistentDataPath, "savegame.json");
        
        // Initialize game data
        currentGameData = new GameData();
    }
    
    public void SaveGame()
    {
        try
        {
            // Update current game state
            UpdateGameData();
            
            // Convert to JSON
            string jsonData = JsonUtility.ToJson(currentGameData, true);
            
            // Save to file
            File.WriteAllText(saveFilePath, jsonData);
            
            Debug.Log("Game saved successfully to: " + saveFilePath);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to save game: " + e.Message);
        }
    }
    
    public void LoadGame()
    {
        try
        {
            if (File.Exists(saveFilePath))
            {
                // Read file
                string jsonData = File.ReadAllText(saveFilePath);
                
                // Parse JSON
                currentGameData = JsonUtility.FromJson<GameData>(jsonData);
                
                // Apply loaded data
                ApplyGameData();
                
                Debug.Log("Game loaded successfully from: " + saveFilePath);
            }
            else
            {
                // No save file exists, start new game
                Debug.Log("No save file found, starting new game");
                StartNewGame();
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to load game: " + e.Message);
            StartNewGame();
        }
    }
    
    public void StartNewGame()
    {
        currentGameData = new GameData();
        ApplyGameData();
        Debug.Log("Started new game");
    }
    
    void UpdateGameData()
    {
        if (player != null)
        {
            // Update player position and health
            currentGameData.playerPosition = player.transform.position;
            currentGameData.currentHealth = player.currentHealth;
            currentGameData.maxHealth = player.maxHealth;
            
            // Update current scene
            currentGameData.currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        }
    }
    
    void ApplyGameData()
    {
        if (player != null && currentGameData != null)
        {
            // Set player position and health
            player.transform.position = currentGameData.playerPosition;
            player.currentHealth = currentGameData.currentHealth;
            player.maxHealth = currentGameData.maxHealth;
            
            // Apply unlocked abilities
            foreach (string ability in currentGameData.unlockedAbilities)
            {
                player.UnlockAbility(ability);
            }
        }
    }
    
    // Progression Methods
    public void UnlockAbility(string abilityName)
    {
        if (!currentGameData.unlockedAbilities.Contains(abilityName))
        {
            currentGameData.unlockedAbilities.Add(abilityName);
            
            if (player != null)
            {
                player.UnlockAbility(abilityName);
            }
            
            Debug.Log($"Unlocked ability: {abilityName}");
            
            // Show unlock notification
            ShowAbilityUnlockNotification(abilityName);
        }
    }
    
    public bool HasAbility(string abilityName)
    {
        return currentGameData.unlockedAbilities.Contains(abilityName);
    }
    
    public void CollectItem(string itemId)
    {
        if (!currentGameData.collectedItems.Contains(itemId))
        {
            currentGameData.collectedItems.Add(itemId);
            Debug.Log($"Collected item: {itemId}");
        }
    }
    
    public bool HasItem(string itemId)
    {
        return currentGameData.collectedItems.Contains(itemId);
    }
    
    public void VisitRoom(string roomId)
    {
        if (!currentGameData.visitedRooms.Contains(roomId))
        {
            currentGameData.visitedRooms.Add(roomId);
            Debug.Log($"Visited room: {roomId}");
        }
    }
    
    public bool HasVisitedRoom(string roomId)
    {
        return currentGameData.visitedRooms.Contains(roomId);
    }
    
    public void SetGameFlag(string flagName, bool value)
    {
        currentGameData.gameFlags[flagName] = value;
        Debug.Log($"Set flag {flagName} to {value}");
    }
    
    public bool GetGameFlag(string flagName)
    {
        return currentGameData.gameFlags.ContainsKey(flagName) && currentGameData.gameFlags[flagName];
    }
    
    // UI Methods
    void ShowAbilityUnlockNotification(string abilityName)
    {
        // Create UI notification for ability unlock
        // This will be implemented when we add UI system
        Debug.Log($"🎉 New Ability Unlocked: {abilityName.ToUpper()}!");
    }
    
    public void ShowGameStats()
    {
        Debug.Log("=== GAME STATS ===");
        Debug.Log($"Playtime: {FormatTime(currentGameData.playtime)}");
        Debug.Log($"Health: {currentGameData.currentHealth}/{currentGameData.maxHealth}");
        Debug.Log($"Abilities: {currentGameData.unlockedAbilities.Count}/{availableAbilities.Count}");
        Debug.Log($"Rooms Visited: {currentGameData.visitedRooms.Count}");
        Debug.Log($"Items Collected: {currentGameData.collectedItems.Count}");
        Debug.Log("==================");
    }
    
    string FormatTime(float timeInSeconds)
    {
        int hours = (int)(timeInSeconds / 3600);
        int minutes = (int)((timeInSeconds % 3600) / 60);
        int seconds = (int)(timeInSeconds % 60);
        return $"{hours:D2}:{minutes:D2}:{seconds:D2}";
    }
    
    // Scene Management
    public void LoadScene(string sceneName)
    {
        // Save before changing scenes
        SaveGame();
        
        // Load new scene
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }
    
    // Mobile-specific methods
    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            // Auto-save when app is paused (going to background on mobile)
            SaveGame();
        }
    }
    
    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            // Auto-save when app loses focus
            SaveGame();
        }
    }
    
    void OnDestroy()
    {
        // Save game when application is closing
        if (this == Instance)
        {
            SaveGame();
        }
    }
}
