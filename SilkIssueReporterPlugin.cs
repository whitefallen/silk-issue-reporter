using System;
using System.Collections.Generic;
using System.IO;
using BepInEx;
using BepInEx.Logging;
using Newtonsoft.Json;
using UnityEngine;

namespace SilkIssueReporter
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class SilkIssueReporterPlugin : BaseUnityPlugin
    {
        public const string PluginGUID = "whitefallen.silkissuereporter";
        public const string PluginName = "Silk Issue Reporter";
        public const string PluginVersion = "1.0.0";

        private static SilkIssueReporterPlugin Instance;
        internal new static ManualLogSource Logger;
        
        private DeathTracker deathTracker;
        private ConsoleCommands consoleCommands;
        private string saveDataPath;

        private void Awake()
        {
            Logger = base.Logger;
            Instance = this;

            // Initialize save data path
            saveDataPath = Path.Combine(Paths.ConfigPath, "SilkIssueReporter");
            if (!Directory.Exists(saveDataPath))
            {
                Directory.CreateDirectory(saveDataPath);
            }

            // Initialize death tracker
            deathTracker = new DeathTracker(saveDataPath);

            // Initialize console commands
            GameObject commandsObj = new GameObject("SilkIssueReporterCommands");
            UnityEngine.Object.DontDestroyOnLoad(commandsObj);
            consoleCommands = commandsObj.AddComponent<ConsoleCommands>();
            consoleCommands.Initialize(deathTracker);

            Logger.LogInfo($"Plugin {PluginName} is loaded!");

            // Subscribe to game events
            SubscribeToEvents();
        }

        private void SubscribeToEvents()
        {
            // Hook into Unity's scene management to detect when game is loaded
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
            
            Logger.LogInfo("Subscribed to game events");
        }

        private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
        {
            Logger.LogInfo($"Scene loaded: {scene.name}");
            
            // Try to find and hook into player death events
            HookPlayerEvents();
        }

        private void HookPlayerEvents()
        {
            // This will need to be updated when Silksong is released and we know the actual class names
            // For now, we'll create a system that can be easily adapted
            
            try
            {
                // Look for common Unity objects that might represent the player
                GameObject player = GameObject.FindWithTag("Player");
                if (player == null)
                {
                    // Try alternative ways to find the player object
                    player = GameObject.Find("Knight");
                    if (player == null)
                    {
                        player = GameObject.Find("Player");
                    }
                }

                if (player != null)
                {
                    Logger.LogInfo($"Found player object: {player.name}");
                    
                    // Add our death detection component to the player
                    DeathDetector deathDetector = player.GetComponent<DeathDetector>();
                    if (deathDetector == null)
                    {
                        deathDetector = player.AddComponent<DeathDetector>();
                    }
                    
                    deathDetector.Initialize(deathTracker);
                }
                else
                {
                    Logger.LogWarning("Could not find player object");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error hooking player events: {ex}");
            }
        }

        private void OnDestroy()
        {
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }
}