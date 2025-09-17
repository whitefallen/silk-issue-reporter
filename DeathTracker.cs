using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using BepInEx.Logging;

namespace SilkIssueReporter
{
    public class DeathTracker
    {
        private readonly string saveDataPath;
        private readonly string deathDataFileName = "death_statistics.json";
        private DeathStatistics currentStats;
        private ManualLogSource logger;

        public DeathTracker(string saveDataPath)
        {
            this.saveDataPath = saveDataPath;
            this.logger = SilkIssueReporterPlugin.Logger;
            LoadDeathStatistics();
        }

        public void RecordDeath(DeathCause cause, string location = "", string additionalInfo = "")
        {
            try
            {
                string currentSaveSlot = GetCurrentSaveSlot();
                
                if (!currentStats.SaveFileStats.ContainsKey(currentSaveSlot))
                {
                    currentStats.SaveFileStats[currentSaveSlot] = new SaveFileDeathData();
                }

                var saveData = currentStats.SaveFileStats[currentSaveSlot];
                
                // Update death counters
                if (!saveData.DeathCounts.ContainsKey(cause))
                {
                    saveData.DeathCounts[cause] = 0;
                }
                saveData.DeathCounts[cause]++;
                
                // Record location if provided
                if (!string.IsNullOrEmpty(location))
                {
                    if (!saveData.LocationDeaths.ContainsKey(location))
                    {
                        saveData.LocationDeaths[location] = new Dictionary<DeathCause, int>();
                    }
                    
                    if (!saveData.LocationDeaths[location].ContainsKey(cause))
                    {
                        saveData.LocationDeaths[location][cause] = 0;
                    }
                    saveData.LocationDeaths[location][cause]++;
                }

                // Add detailed death record
                var deathRecord = new DeathRecord
                {
                    Timestamp = DateTime.Now,
                    Cause = cause,
                    Location = location,
                    AdditionalInfo = additionalInfo
                };
                
                saveData.DeathHistory.Add(deathRecord);
                
                // Update totals
                saveData.TotalDeaths++;
                currentStats.TotalDeathsAllSaves++;

                logger.LogInfo($"Death recorded: {cause} in {location} (Total: {saveData.TotalDeaths})");
                
                SaveDeathStatistics();
            }
            catch (Exception ex)
            {
                logger.LogError($"Error recording death: {ex}");
            }
        }

        private string GetCurrentSaveSlot()
        {
            // This will need to be adapted based on how Silksong handles save files
            // For now, we'll use a placeholder system
            try
            {
                // Try to detect current save slot from game state
                // This is a placeholder implementation
                return "SaveSlot_1"; // Default to slot 1 for now
            }
            catch
            {
                return "SaveSlot_Unknown";
            }
        }

        private void LoadDeathStatistics()
        {
            string filePath = Path.Combine(saveDataPath, deathDataFileName);
            
            try
            {
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    currentStats = JsonConvert.DeserializeObject<DeathStatistics>(json) ?? new DeathStatistics();
                    logger.LogInfo("Death statistics loaded successfully");
                }
                else
                {
                    currentStats = new DeathStatistics();
                    logger.LogInfo("Created new death statistics file");
                }
            }
            catch (Exception ex)
            {
                logger.LogError($"Error loading death statistics: {ex}");
                currentStats = new DeathStatistics();
            }
        }

        private void SaveDeathStatistics()
        {
            string filePath = Path.Combine(saveDataPath, deathDataFileName);
            
            try
            {
                string json = JsonConvert.SerializeObject(currentStats, Formatting.Indented);
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                logger.LogError($"Error saving death statistics: {ex}");
            }
        }

        public DeathStatistics GetStatistics()
        {
            return currentStats;
        }

        public void ResetStatistics(string saveSlot = null)
        {
            if (string.IsNullOrEmpty(saveSlot))
            {
                currentStats = new DeathStatistics();
                logger.LogInfo("All death statistics reset");
            }
            else if (currentStats.SaveFileStats.ContainsKey(saveSlot))
            {
                currentStats.SaveFileStats.Remove(saveSlot);
                logger.LogInfo($"Death statistics reset for save slot: {saveSlot}");
            }
            
            SaveDeathStatistics();
        }
    }
}