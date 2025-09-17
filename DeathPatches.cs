using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using BepInEx.Logging;

namespace SilkIssueReporter
{
    /// <summary>
    /// Harmony patches for intercepting game death events and health changes
    /// </summary>
    public static class DeathPatches
    {
        private static ManualLogSource logger;
        private static DeathTracker deathTracker;
        
        public static void Initialize(DeathTracker tracker, ManualLogSource log)
        {
            deathTracker = tracker;
            logger = log;
            
            try
            {
                var harmony = new Harmony("whitefallen.silkissuereporter.patches");
                
                // Apply all patches in this class
                harmony.PatchAll(typeof(DeathPatches));
                
                logger.LogInfo("Harmony patches applied successfully");
            }
            catch (Exception ex)
            {
                logger.LogError($"Failed to apply Harmony patches: {ex}");
            }
        }

        /// <summary>
        /// Patch for generic health component death detection
        /// This will need to be updated with actual Silksong class names when available
        /// </summary>
        [HarmonyPatch]
        public static class HealthComponentPatch
        {
            // This method dynamically finds classes to patch
            static IEnumerable<MethodBase> TargetMethods()
            {
                var targetMethods = new List<MethodBase>();
                
                try
                {
                    // Look for common health/death related methods in loaded assemblies
                    foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
                    {
                        try
                        {
                            foreach (var type in assembly.GetTypes())
                            {
                                // Look for methods that might handle player death
                                var deathMethods = FindDeathMethods(type);
                                targetMethods.AddRange(deathMethods);
                            }
                        }
                        catch (Exception ex)
                        {
                            // Skip assemblies that can't be processed
                            logger?.LogWarning($"Skipping assembly {assembly.FullName}: {ex.Message}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    logger?.LogError($"Error finding target methods: {ex}");
                }
                
                return targetMethods;
            }

            private static List<MethodBase> FindDeathMethods(Type type)
            {
                var methods = new List<MethodBase>();
                
                try
                {
                    // Look for methods with names that suggest death handling
                    var potentialNames = new[] { "Die", "Death", "Kill", "OnDeath", "TakeDamage", "SetHealth", "OnKilled" };
                    
                    foreach (var methodName in potentialNames)
                    {
                        var method = type.GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                        if (method != null && !method.IsGenericMethod)
                        {
                            methods.Add(method);
                            logger?.LogInfo($"Found potential death method: {type.Name}.{methodName}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    logger?.LogWarning($"Error processing type {type.Name}: {ex.Message}");
                }
                
                return methods;
            }

            static void Postfix(object __instance, MethodBase __originalMethod)
            {
                try
                {
                    // Check if this is a player-related death
                    if (IsPlayerDeathEvent(__instance))
                    {
                        var cause = DetermineDeathCause(__instance, __originalMethod);
                        var location = GetDeathLocation(__instance);
                        
                        deathTracker?.RecordDeath(cause, location, $"Method: {__originalMethod.Name}");
                        logger?.LogInfo($"Death intercepted via Harmony: {cause} at {location}");
                    }
                }
                catch (Exception ex)
                {
                    logger?.LogError($"Error in death patch postfix: {ex}");
                }
            }
        }

        /// <summary>
        /// Specific patch for damage dealing methods
        /// </summary>
        [HarmonyPatch]
        public static class DamagePatch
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
                                // Look for damage-related methods
                                var damageMethod = type.GetMethod("TakeDamage", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                                if (damageMethod != null)
                                {
                                    targetMethods.Add(damageMethod);
                                }
                                
                                var hitMethod = type.GetMethod("Hit", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                                if (hitMethod != null)
                                {
                                    targetMethods.Add(hitMethod);
                                }
                            }
                        }
                        catch { /* Skip problematic assemblies */ }
                    }
                }
                catch (Exception ex)
                {
                    logger?.LogError($"Error finding damage methods: {ex}");
                }
                
                return targetMethods;
            }

            static void Prefix(object __instance, ref object[] __args)
            {
                try
                {
                    if (IsPlayerDamageEvent(__instance))
                    {
                        // Store damage source information for potential death detection
                        StoreDamageSource(__instance, __args);
                    }
                }
                catch (Exception ex)
                {
                    logger?.LogError($"Error in damage patch prefix: {ex}");
                }
            }
        }

        private static bool IsPlayerDeathEvent(object instance)
        {
            if (instance == null) return false;
            
            try
            {
                var type = instance.GetType();
                var typeName = type.Name.ToLower();
                
                // Check if this looks like a player-related class
                return typeName.Contains("player") || 
                       typeName.Contains("knight") || 
                       typeName.Contains("hero") ||
                       typeName.Contains("character");
            }
            catch
            {
                return false;
            }
        }

        private static bool IsPlayerDamageEvent(object instance)
        {
            return IsPlayerDeathEvent(instance);
        }

        private static DeathCause DetermineDeathCause(object instance, MethodBase method)
        {
            try
            {
                // Use the intelligent death cause inferencer
                var location = GetDeathLocation(instance);
                var cause = DeathCauseInferencer.InferDeathCause(instance, method.Name, location);
                
                if (cause != DeathCause.Unknown)
                    return cause;

                // Fallback to basic method name analysis
                return FallbackDeathCauseAnalysis(instance, method);
            }
            catch (Exception ex)
            {
                logger?.LogWarning($"Error determining death cause: {ex.Message}");
                return DeathCause.Unknown;
            }
        }

        private static DeathCause FallbackDeathCauseAnalysis(object instance, MethodBase method)
        {
            try
            {
                // Simple analysis as fallback
                var methodName = method.Name.ToLower();
                var instanceType = instance.GetType().Name.ToLower();

                // Method name patterns
                if (methodName.Contains("fall")) return DeathCause.FallingDamage;
                if (methodName.Contains("explode") || methodName.Contains("blast")) return DeathCause.Explosion;
                
                // Instance type patterns
                if (instanceType.Contains("enemy")) return DeathCause.BasicEnemy;
                if (instanceType.Contains("boss")) return DeathCause.Boss;
                if (instanceType.Contains("hazard") || instanceType.Contains("trap")) return DeathCause.Trap;

                return DeathCause.Unknown;
            }
            catch
            {
                return DeathCause.Unknown;
            }
        }

        private static string GetDeathLocation(object instance)
        {
            try
            {
                // Try to get location from the game object
                if (instance is MonoBehaviour monoBehaviour)
                {
                    var sceneName = monoBehaviour.gameObject.scene.name;
                    return !string.IsNullOrEmpty(sceneName) ? sceneName : "Unknown Location";
                }
                
                return UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            }
            catch
            {
                return "Unknown Location";
            }
        }

        private static readonly Dictionary<object, DamageSourceInfo> damageSourceCache = new Dictionary<object, DamageSourceInfo>();

        private static void StoreDamageSource(object instance, object[] args)
        {
            try
            {
                var sourceInfo = new DamageSourceInfo
                {
                    Timestamp = DateTime.Now,
                    Args = args,
                    SourceType = args?.Length > 0 ? args[0]?.GetType().Name : "Unknown"
                };
                
                damageSourceCache[instance] = sourceInfo;
                
                // Clean old entries
                CleanOldDamageEntries();
            }
            catch (Exception ex)
            {
                logger?.LogWarning($"Error storing damage source: {ex.Message}");
            }
        }

        private static void CleanOldDamageEntries()
        {
            var cutoff = DateTime.Now.AddSeconds(-30); // Keep entries for 30 seconds
            var toRemove = new List<object>();
            
            foreach (var kvp in damageSourceCache)
            {
                if (kvp.Value.Timestamp < cutoff)
                {
                    toRemove.Add(kvp.Key);
                }
            }
            
            foreach (var key in toRemove)
            {
                damageSourceCache.Remove(key);
            }
        }

        private struct DamageSourceInfo
        {
            public DateTime Timestamp;
            public object[] Args;
            public string SourceType;
        }
    }
}