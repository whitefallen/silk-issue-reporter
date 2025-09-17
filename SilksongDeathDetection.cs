using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using BepInEx.Logging;

namespace SilkIssueReporter
{
    /// <summary>
    /// Hollow Knight/Silksong specific death detection using game's internal systems
    /// Based on common patterns from existing Hollow Knight mods
    /// </summary>
    public static class SilksongDeathDetection
    {
        private static ManualLogSource logger;
        private static DeathTracker deathTracker;
        
        public static void Initialize(DeathTracker tracker, ManualLogSource log)
        {
            deathTracker = tracker;
            logger = log;
            
            try
            {
                var harmony = new Harmony("whitefallen.silkissuereporter.silksong");
                
                // Apply Hollow Knight/Silksong specific patches
                harmony.PatchAll(typeof(SilksongDeathDetection));
                
                logger.LogInfo("Silksong-specific death detection patches applied");
            }
            catch (Exception ex)
            {
                logger.LogError($"Failed to apply Silksong death patches: {ex}");
            }
        }

        /// <summary>
        /// Patch for health manager death - common pattern in Hollow Knight mods
        /// </summary>
        [HarmonyPatch]
        public static class HealthManagerPatch
        {
            static IEnumerable<MethodBase> TargetMethods()
            {
                var targetMethods = new List<MethodBase>();
                
                try
                {
                    // Look for HealthManager or similar health management classes
                    foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
                    {
                        try
                        {
                            foreach (var type in assembly.GetTypes())
                            {
                                var typeName = type.Name.ToLower();
                                
                                // Common Hollow Knight health manager patterns
                                if (typeName.Contains("healthmanager") || 
                                    typeName.Contains("playerdata") ||
                                    typeName.Contains("herodeath"))
                                {
                                    // Look for death/damage methods
                                    var methods = new[] { "Die", "TakeDamage", "Death", "OnDeath", "Kill" };
                                    
                                    foreach (var methodName in methods)
                                    {
                                        var method = type.GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                                        if (method != null)
                                        {
                                            targetMethods.Add(method);
                                            logger?.LogInfo($"Found health method: {type.Name}.{methodName}");
                                        }
                                    }
                                }
                            }
                        }
                        catch { /* Skip problematic assemblies */ }
                    }
                }
                catch (Exception ex)
                {
                    logger?.LogError($"Error finding health manager methods: {ex}");
                }
                
                return targetMethods;
            }

            static void Postfix(object __instance, MethodBase __originalMethod)
            {
                try
                {
                    if (IsPlayerHealthManager(__instance))
                    {
                        var cause = DetermineDeathCauseFromGame(__instance);
                        var location = GetCurrentSceneName();
                        
                        deathTracker?.RecordDeath(cause, location, $"HealthManager: {__originalMethod.Name}");
                        logger?.LogInfo($"Player death detected: {cause} at {location}");
                    }
                }
                catch (Exception ex)
                {
                    logger?.LogError($"Error in health manager patch: {ex}");
                }
            }
        }

        /// <summary>
        /// Patch for hazard detection using game enums
        /// </summary>
        [HarmonyPatch]
        public static class HazardEnumPatch
        {
            static IEnumerable<MethodBase> TargetMethods()
            {
                var targetMethods = new List<MethodBase>();
                
                try
                {
                    foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
                    {
                        try
                        {
                            foreach (var type in assembly.GetTypes())
                            {
                                // Look for hazard-related classes
                                var typeName = type.Name.ToLower();
                                if (typeName.Contains("hazard") || 
                                    typeName.Contains("damage") ||
                                    typeName.Contains("spike") ||
                                    typeName.Contains("trap"))
                                {
                                    var method = type.GetMethod("OnTriggerEnter2D", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                                    if (method != null)
                                    {
                                        targetMethods.Add(method);
                                        logger?.LogInfo($"Found hazard trigger: {type.Name}");
                                    }
                                }
                            }
                        }
                        catch { /* Skip problematic assemblies */ }
                    }
                }
                catch (Exception ex)
                {
                    logger?.LogError($"Error finding hazard methods: {ex}");
                }
                
                return targetMethods;
            }

            static void Postfix(object __instance, Collider2D other)
            {
                try
                {
                    if (IsPlayerCollider(other))
                    {
                        var hazardType = GetHazardTypeFromEnum(__instance);
                        var location = GetCurrentSceneName();
                        
                        // Store hazard info for potential death
                        StoreLastHazardEncounter(hazardType, location, __instance);
                        logger?.LogInfo($"Player encountered hazard: {hazardType}");
                    }
                }
                catch (Exception ex)
                {
                    logger?.LogError($"Error in hazard patch: {ex}");
                }
            }
        }

        /// <summary>
        /// Patch for enemy FSM detection - PlayMaker is commonly used in Hollow Knight
        /// </summary>
        [HarmonyPatch]
        public static class EnemyFSMPatch
        {
            static IEnumerable<MethodBase> TargetMethods()
            {
                var targetMethods = new List<MethodBase>();
                
                try
                {
                    foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
                    {
                        try
                        {
                            foreach (var type in assembly.GetTypes())
                            {
                                var typeName = type.Name.ToLower();
                                
                                // PlayMaker FSM patterns
                                if (typeName.Contains("playmakerfsm") || 
                                    typeName.Contains("fsm") ||
                                    typeName.Contains("enemyfsm"))
                                {
                                    // Look for attack/damage dealing methods
                                    var methods = new[] { "Attack", "DealDamage", "Hit", "Strike", "Damage" };
                                    
                                    foreach (var methodName in methods)
                                    {
                                        var method = type.GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                                        if (method != null)
                                        {
                                            targetMethods.Add(method);
                                            logger?.LogInfo($"Found enemy FSM method: {type.Name}.{methodName}");
                                        }
                                    }
                                }
                            }
                        }
                        catch { /* Skip problematic assemblies */ }
                    }
                }
                catch (Exception ex)
                {
                    logger?.LogError($"Error finding FSM methods: {ex}");
                }
                
                return targetMethods;
            }

            static void Postfix(object __instance, MethodBase __originalMethod)
            {
                try
                {
                    var enemyInfo = GetEnemyInfoFromFSM(__instance);
                    if (enemyInfo != null && IsAttackingPlayer(__instance))
                    {
                        var location = GetCurrentSceneName();
                        StoreLastEnemyEncounter(enemyInfo, location, __instance);
                        logger?.LogInfo($"Enemy attack detected: {enemyInfo.Type} - {enemyInfo.Name}");
                    }
                }
                catch (Exception ex)
                {
                    logger?.LogError($"Error in enemy FSM patch: {ex}");
                }
            }
        }

        #region Helper Methods

        private static bool IsPlayerHealthManager(object instance)
        {
            try
            {
                var typeName = instance.GetType().Name.ToLower();
                return typeName.Contains("player") || 
                       typeName.Contains("hero") || 
                       typeName.Contains("knight");
            }
            catch
            {
                return false;
            }
        }

        private static bool IsPlayerCollider(Collider2D collider)
        {
            try
            {
                if (collider?.gameObject == null) return false;
                
                var name = collider.gameObject.name.ToLower();
                var tag = collider.gameObject.tag?.ToLower() ?? "";
                
                return name.Contains("player") || 
                       name.Contains("hero") || 
                       name.Contains("knight") ||
                       tag.Contains("player");
            }
            catch
            {
                return false;
            }
        }

        private static DeathCause DetermineDeathCauseFromGame(object healthManager)
        {
            // Check if we have recent hazard or enemy encounter data
            var recentHazard = GetRecentHazardEncounter();
            var recentEnemy = GetRecentEnemyEncounter();
            
            // Prioritize based on timing and context
            if (recentHazard.HasValue && IsRecentEncounter(recentHazard.Value.Timestamp))
            {
                return recentHazard.Value.Cause;
            }
            
            if (recentEnemy.HasValue && IsRecentEncounter(recentEnemy.Value.Timestamp))
            {
                return recentEnemy.Value.Cause;
            }
            
            return DeathCause.Unknown;
        }

        private static DeathCause GetHazardTypeFromEnum(object hazardInstance)
        {
            try
            {
                var type = hazardInstance.GetType();
                
                // Look for enum fields that might indicate hazard type
                var fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                
                foreach (var field in fields)
                {
                    if (field.FieldType.IsEnum)
                    {
                        var enumValue = field.GetValue(hazardInstance);
                        if (enumValue != null)
                        {
                            return MapHazardEnumToDeathCause(enumValue.ToString());
                        }
                    }
                }
                
                // Fallback to object name analysis
                var objectName = GetGameObjectName(hazardInstance);
                return DeathCauseInferencer.InferDeathCause(hazardInstance, "", "");
            }
            catch
            {
                return DeathCause.Unknown;
            }
        }

        private static EnemyInfo GetEnemyInfoFromFSM(object fsmInstance)
        {
            try
            {
                // Extract enemy information from FSM instance
                var gameObject = GetGameObjectFromFSM(fsmInstance);
                if (gameObject != null)
                {
                    var name = gameObject.name;
                    var enemyType = DetermineEnemyTypeFromFSM(fsmInstance);
                    
                    return new EnemyInfo
                    {
                        Name = name,
                        Type = enemyType,
                        FSMInstance = fsmInstance
                    };
                }
            }
            catch (Exception ex)
            {
                logger?.LogWarning($"Error extracting enemy info from FSM: {ex.Message}");
            }
            
            return null;
        }

        private static DeathCause MapHazardEnumToDeathCause(string enumValue)
        {
            var value = enumValue.ToLower();
            
            if (value.Contains("spike")) return DeathCause.Spikes;
            if (value.Contains("acid")) return DeathCause.Acid;
            if (value.Contains("lava") || value.Contains("magma")) return DeathCause.Magma;
            if (value.Contains("cold") || value.Contains("ice")) return DeathCause.Cold;
            if (value.Contains("electric")) return DeathCause.Electricity;
            if (value.Contains("poison")) return DeathCause.Poison;
            
            return DeathCause.Unknown;
        }

        #region Data Storage for Recent Encounters

        private static (DateTime Timestamp, DeathCause Cause)? lastHazardEncounter;
        private static (DateTime Timestamp, DeathCause Cause)? lastEnemyEncounter;

        private static void StoreLastHazardEncounter(DeathCause cause, string location, object instance)
        {
            lastHazardEncounter = (DateTime.Now, cause);
        }

        private static void StoreLastEnemyEncounter(EnemyInfo enemyInfo, string location, object instance)
        {
            lastEnemyEncounter = (DateTime.Now, enemyInfo.Type);
        }

        private static (DateTime Timestamp, DeathCause Cause)? GetRecentHazardEncounter()
        {
            return lastHazardEncounter;
        }

        private static (DateTime Timestamp, DeathCause Cause)? GetRecentEnemyEncounter()
        {
            return lastEnemyEncounter;
        }

        private static bool IsRecentEncounter(DateTime timestamp)
        {
            return DateTime.Now.Subtract(timestamp).TotalSeconds < 2.0; // Within 2 seconds
        }

        #endregion

        #region Utility Methods

        private static string GetCurrentSceneName()
        {
            try
            {
                return UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            }
            catch
            {
                return "Unknown Scene";
            }
        }

        private static string GetGameObjectName(object instance)
        {
            try
            {
                if (instance is MonoBehaviour mb && mb.gameObject != null)
                    return mb.gameObject.name;
                
                return instance?.ToString() ?? "Unknown";
            }
            catch
            {
                return "Unknown";
            }
        }

        private static GameObject GetGameObjectFromFSM(object fsmInstance)
        {
            try
            {
                // Common patterns for getting GameObject from FSM
                var gameObjectProperty = fsmInstance.GetType().GetProperty("gameObject");
                if (gameObjectProperty != null)
                {
                    return gameObjectProperty.GetValue(fsmInstance) as GameObject;
                }
                
                // Alternative patterns
                var ownerProperty = fsmInstance.GetType().GetProperty("Owner");
                if (ownerProperty != null)
                {
                    var owner = ownerProperty.GetValue(fsmInstance);
                    if (owner is GameObject go) return go;
                    if (owner is MonoBehaviour mb) return mb.gameObject;
                }
            }
            catch { }
            
            return null;
        }

        private static DeathCause DetermineEnemyTypeFromFSM(object fsmInstance)
        {
            try
            {
                var gameObject = GetGameObjectFromFSM(fsmInstance);
                if (gameObject != null)
                {
                    return DeathCauseInferencer.InferDeathCause(gameObject, "", "");
                }
            }
            catch { }
            
            return DeathCause.BasicEnemy;
        }

        private static bool IsAttackingPlayer(object fsmInstance)
        {
            // This would need to be implemented based on actual FSM state analysis
            // For now, assume any FSM method call could be an attack
            return true;
        }

        private class EnemyInfo
        {
            public string Name { get; set; }
            public DeathCause Type { get; set; }
            public object FSMInstance { get; set; }
        }

        #endregion

        #endregion
    }
}