using System;
using System.Collections.Generic;
using UnityEngine;
using BepInEx.Logging;

namespace SilkIssueReporter
{
    public class DeathDetector : MonoBehaviour
    {
        private DeathTracker deathTracker;
        private ManualLogSource logger;
        private bool isInitialized = false;
        
        // Cached references
        private Transform playerTransform;
        private float lastHealth = 100f;
        private bool wasAlive = true;

        public void Initialize(DeathTracker tracker)
        {
            deathTracker = tracker;
            logger = SilkIssueReporterPlugin.Logger;
            playerTransform = transform;
            isInitialized = true;
            
            logger.LogInfo("DeathDetector initialized");
        }

        private void Update()
        {
            if (!isInitialized || deathTracker == null)
                return;

            // Monitor player health and state
            MonitorPlayerHealth();
            
            // Check for environmental hazards
            CheckEnvironmentalHazards();
        }

        private void MonitorPlayerHealth()
        {
            try
            {
                // This will need to be adapted based on Silksong's actual health system
                // For now, we'll create a system that can detect common death scenarios
                
                // Try to find health component (placeholder implementation)
                var healthComponent = GetComponent<MonoBehaviour>();
                if (healthComponent != null)
                {
                    // Check if player has died by looking for common indicators
                    CheckForDeathIndicators();
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning($"Error monitoring player health: {ex.Message}");
            }
        }

        private void CheckForDeathIndicators()
        {
            // Look for common death indicators in Unity games
            
            // Check if player object is being destroyed or disabled
            if (!gameObject.activeInHierarchy && wasAlive)
            {
                OnPlayerDeath();
                wasAlive = false;
                return;
            }

            // Reset alive status if player is active
            if (gameObject.activeInHierarchy)
            {
                wasAlive = true;
            }
        }

        private void CheckEnvironmentalHazards()
        {
            if (playerTransform == null)
                return;

            try
            {
                // Check for collisions with hazardous objects
                Collider2D playerCollider = GetComponent<Collider2D>();
                if (playerCollider == null)
                    playerCollider = GetComponentInChildren<Collider2D>();

                if (playerCollider != null)
                {
                    // Get overlapping colliders
                    Collider2D[] overlapping = new Collider2D[10];
                    int count = playerCollider.OverlapCollider(new ContactFilter2D(), overlapping);

                    for (int i = 0; i < count; i++)
                    {
                        if (overlapping[i] != null)
                        {
                            CheckHazardCollision(overlapping[i]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning($"Error checking environmental hazards: {ex.Message}");
            }
        }

        private void CheckHazardCollision(Collider2D hazard)
        {
            if (hazard == null || hazard.gameObject == gameObject)
                return;

            string hazardName = hazard.gameObject.name.ToLower();
            string hazardTag = hazard.gameObject.tag?.ToLower() ?? "";

            // Detect hazard type based on name and tag
            DeathCause? detectedCause = DetectHazardType(hazardName, hazardTag);
            
            if (detectedCause.HasValue)
            {
                // Store potential death cause for when death actually occurs
                lastDetectedHazard = detectedCause.Value;
                lastDetectedLocation = GetCurrentLocation();
            }
        }

        private DeathCause lastDetectedHazard = DeathCause.Unknown;
        private string lastDetectedLocation = "";

        private DeathCause? DetectHazardType(string name, string tag)
        {
            // Use the new intelligent inference system instead of hardcoded lookups
            try
            {
                // Create a mock object for analysis
                var mockObject = new { Name = name, Tag = tag };
                
                var inferredCause = DeathCauseInferencer.InferDeathCause(
                    mockObject, 
                    methodName: "", 
                    locationContext: GetCurrentLocation()
                );

                return inferredCause != DeathCause.Unknown ? inferredCause : null;
            }
            catch (Exception ex)
            {
                logger.LogWarning($"Error using death cause inferencer: {ex.Message}");
                
                // Fallback to simple pattern matching
                return InferFromNameAndTag(name, tag);
            }
        }

        private DeathCause? InferFromNameAndTag(string name, string tag)
        {
            // Simplified fallback inference
            var text = $"{name} {tag}".ToLower();
            
            if (text.Contains("spike") || text.Contains("thorn")) return DeathCause.Spikes;
            if (text.Contains("acid") || text.Contains("poison")) return DeathCause.Acid;
            if (text.Contains("lava") || text.Contains("magma")) return DeathCause.Magma;
            if (text.Contains("cold") || text.Contains("ice")) return DeathCause.Cold;
            if (text.Contains("electric") || text.Contains("shock")) return DeathCause.Electricity;
            
            if (text.Contains("enemy") || text.Contains("hostile"))
            {
                if (text.Contains("boss")) return DeathCause.Boss;
                if (text.Contains("fly") || text.Contains("air")) return DeathCause.FlyingEnemy;
                return DeathCause.BasicEnemy;
            }
            
            return null;
        }

        private string GetCurrentLocation()
        {
            try
            {
                // Try to get the current scene name as location
                string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
                
                // Try to get more specific location if possible
                // This could be enhanced to detect specific areas within scenes
                
                return string.IsNullOrEmpty(sceneName) ? "Unknown Location" : sceneName;
            }
            catch
            {
                return "Unknown Location";
            }
        }

        private void OnPlayerDeath()
        {
            try
            {
                DeathCause cause = lastDetectedHazard != DeathCause.Unknown ? lastDetectedHazard : DeathCause.Unknown;
                string location = !string.IsNullOrEmpty(lastDetectedLocation) ? lastDetectedLocation : GetCurrentLocation();
                
                deathTracker.RecordDeath(cause, location);
                
                logger.LogInfo($"Player death detected and recorded: {cause} at {location}");
                
                // Reset detection state
                lastDetectedHazard = DeathCause.Unknown;
                lastDetectedLocation = "";
            }
            catch (Exception ex)
            {
                logger.LogError($"Error handling player death: {ex}");
            }
        }

        // Unity collision events
        private void OnTriggerEnter2D(Collider2D other)
        {
            CheckHazardCollision(other);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            CheckHazardCollision(collision.collider);
        }

        // Handle component destruction
        private void OnDestroy()
        {
            logger.LogInfo("DeathDetector component destroyed");
        }
    }
}