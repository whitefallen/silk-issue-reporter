using System;
using System.Text.RegularExpressions;
using UnityEngine;
using BepInEx.Logging;

namespace SilkIssueReporter
{
    /// <summary>
    /// Intelligent death cause inference system that dynamically categorizes death sources
    /// without relying on hardcoded lookup tables
    /// </summary>
    public static class DeathCauseInferencer
    {
        private static ManualLogSource logger => SilkIssueReporterPlugin.Logger;

        /// <summary>
        /// Infer death cause from game object, method context, and environmental data
        /// </summary>
        public static DeathCause InferDeathCause(object damageSource, string methodName = "", string locationContext = "")
        {
            try
            {
                // Analyze multiple data points to infer the death cause
                var analysis = new DeathAnalysis
                {
                    ObjectType = damageSource?.GetType().Name ?? "",
                    ObjectName = GetObjectName(damageSource),
                    ObjectTag = GetObjectTag(damageSource),
                    MethodName = methodName,
                    LocationContext = locationContext,
                    ComponentTypes = GetComponentTypes(damageSource)
                };

                logger?.LogInfo($"Analyzing death cause: {analysis}");

                // Use pattern recognition to categorize
                var category = CategorizeByPattern(analysis);
                logger?.LogInfo($"Inferred death cause: {category} from {analysis.ObjectName}");
                
                return category;
            }
            catch (Exception ex)
            {
                logger?.LogWarning($"Error inferring death cause: {ex.Message}");
                return DeathCause.Unknown;
            }
        }

        private static DeathCause CategorizeByPattern(DeathAnalysis analysis)
        {
            // Environmental hazard patterns
            if (IsEnvironmentalHazard(analysis))
                return CategorizeEnvironmentalHazard(analysis);

            // Enemy patterns
            if (IsEnemyType(analysis))
                return CategorizeEnemyType(analysis);

            // Boss patterns
            if (IsBossType(analysis))
                return CategorizeBossType(analysis);

            // Fall damage detection
            if (IsFallDamage(analysis))
                return DeathCause.FallingDamage;

            // Unknown but trackable
            return DeathCause.Unknown;
        }

        #region Environmental Hazard Detection

        private static bool IsEnvironmentalHazard(DeathAnalysis analysis)
        {
            var text = $"{analysis.ObjectType} {analysis.ObjectName} {analysis.ObjectTag}".ToLower();
            
            // Look for environmental indicators
            var environmentalPatterns = new[]
            {
                @"\b(hazard|trap|damage|hurt|kill|deadly)\b",
                @"\b(spike|thorn|blade|saw|razor)\b",
                @"\b(acid|poison|toxic|corrosive)\b",
                @"\b(lava|magma|molten|fire|burn)\b",
                @"\b(ice|cold|freeze|frost|chill)\b",
                @"\b(electric|shock|lightning|zap)\b",
                @"\b(water|drown|liquid)\b",
                @"\b(pit|void|abyss|fall)\b"
            };

            return environmentalPatterns.Any(pattern => Regex.IsMatch(text, pattern, RegexOptions.IgnoreCase));
        }

        private static DeathCause CategorizeEnvironmentalHazard(DeathAnalysis analysis)
        {
            var text = $"{analysis.ObjectType} {analysis.ObjectName} {analysis.ObjectTag} {analysis.MethodName}".ToLower();

            // Specific environmental hazard detection using pattern matching
            if (Regex.IsMatch(text, @"\b(spike|thorn|needle|blade|saw|razor|sharp)\b", RegexOptions.IgnoreCase))
                return DeathCause.Spikes;

            if (Regex.IsMatch(text, @"\b(acid|poison|toxic|corrosive|venom)\b", RegexOptions.IgnoreCase))
                return DeathCause.Acid;

            if (Regex.IsMatch(text, @"\b(lava|magma|molten|fire|burn|heat)\b", RegexOptions.IgnoreCase))
                return DeathCause.Magma;

            if (Regex.IsMatch(text, @"\b(ice|cold|freeze|frost|chill|snow)\b", RegexOptions.IgnoreCase))
                return DeathCause.Cold;

            if (Regex.IsMatch(text, @"\b(electric|shock|lightning|zap|current)\b", RegexOptions.IgnoreCase))
                return DeathCause.Electricity;

            if (Regex.IsMatch(text, @"\b(water|drown|liquid|flood)\b", RegexOptions.IgnoreCase))
                return DeathCause.Drowning;

            if (Regex.IsMatch(text, @"\b(fall|gravity|pit|void|abyss)\b", RegexOptions.IgnoreCase))
                return DeathCause.FallingDamage;

            if (Regex.IsMatch(text, @"\b(explode|explosion|blast|boom)\b", RegexOptions.IgnoreCase))
                return DeathCause.Explosion;

            if (Regex.IsMatch(text, @"\b(trap|snare|mechanism)\b", RegexOptions.IgnoreCase))
                return DeathCause.Trap;

            // Generic environmental hazard
            return DeathCause.Unknown;
        }

        #endregion

        #region Enemy Detection

        private static bool IsEnemyType(DeathAnalysis analysis)
        {
            var text = $"{analysis.ObjectType} {analysis.ObjectName} {analysis.ObjectTag}".ToLower();

            var enemyPatterns = new[]
            {
                @"\b(enemy|hostile|mob|creature|monster)\b",
                @"\b(attack|combat|weapon|damage)\b",
                @"\b(ai|npc|character)(?!.*player)\b"
            };

            // Check if it's clearly not a boss
            var notBoss = !Regex.IsMatch(text, @"\b(boss|lord|king|queen|master|champion|guardian)\b", RegexOptions.IgnoreCase);
            
            return notBoss && enemyPatterns.Any(pattern => Regex.IsMatch(text, pattern, RegexOptions.IgnoreCase));
        }

        private static DeathCause CategorizeEnemyType(DeathAnalysis analysis)
        {
            var text = $"{analysis.ObjectType} {analysis.ObjectName} {analysis.ObjectTag}".ToLower();

            // Flying enemies
            if (Regex.IsMatch(text, @"\b(fly|flying|air|wing|hover|float|aerial)\b", RegexOptions.IgnoreCase))
                return DeathCause.FlyingEnemy;

            // Elite enemies
            if (Regex.IsMatch(text, @"\b(elite|strong|heavy|armored|veteran|advanced)\b", RegexOptions.IgnoreCase))
                return DeathCause.EliteEnemy;

            // Mini-boss patterns
            if (Regex.IsMatch(text, @"\b(mini|sub|lieutenant|captain|sergeant)\b", RegexOptions.IgnoreCase))
                return DeathCause.MiniBoss;

            // Small creatures/critters
            if (Regex.IsMatch(text, @"\b(small|tiny|critter|bug|insect|pest|swarm)\b", RegexOptions.IgnoreCase))
                return DeathCause.Critters;

            // Ground-based enemies
            if (Regex.IsMatch(text, @"\b(ground|walk|crawl|melee)\b", RegexOptions.IgnoreCase))
                return DeathCause.GroundEnemy;

            return DeathCause.BasicEnemy;
        }

        #endregion

        #region Boss Detection

        private static bool IsBossType(DeathAnalysis analysis)
        {
            var text = $"{analysis.ObjectType} {analysis.ObjectName} {analysis.ObjectTag}".ToLower();

            var bossPatterns = new[]
            {
                @"\b(boss|lord|king|queen|master|champion|guardian|deity)\b",
                @"\b(final|ultimate|supreme|arch|grand)\b",
                @"\b(secret|hidden|optional|special)\b"
            };

            return bossPatterns.Any(pattern => Regex.IsMatch(text, pattern, RegexOptions.IgnoreCase));
        }

        private static DeathCause CategorizeBossType(DeathAnalysis analysis)
        {
            var text = $"{analysis.ObjectType} {analysis.ObjectName} {analysis.ObjectTag}".ToLower();

            if (Regex.IsMatch(text, @"\b(final|ultimate|last|end)\b", RegexOptions.IgnoreCase))
                return DeathCause.FinalBoss;

            if (Regex.IsMatch(text, @"\b(secret|hidden|optional|special|rare)\b", RegexOptions.IgnoreCase))
                return DeathCause.SecretBoss;

            return DeathCause.Boss;
        }

        #endregion

        #region Specific Damage Types

        private static bool IsFallDamage(DeathAnalysis analysis)
        {
            var methodName = analysis.MethodName.ToLower();
            var locationContext = analysis.LocationContext.ToLower();

            return Regex.IsMatch(methodName, @"\b(fall|gravity|impact)\b", RegexOptions.IgnoreCase) ||
                   Regex.IsMatch(locationContext, @"\b(high|cliff|edge|precipice)\b", RegexOptions.IgnoreCase);
        }

        #endregion

        #region Helper Methods

        private static string GetObjectName(object obj)
        {
            try
            {
                if (obj is MonoBehaviour mb && mb.gameObject != null)
                    return mb.gameObject.name ?? "";
                
                if (obj is GameObject go)
                    return go.name ?? "";

                return obj?.ToString() ?? "";
            }
            catch
            {
                return "";
            }
        }

        private static string GetObjectTag(object obj)
        {
            try
            {
                if (obj is MonoBehaviour mb && mb.gameObject != null)
                    return mb.gameObject.tag ?? "";
                
                if (obj is GameObject go)
                    return go.tag ?? "";

                return "";
            }
            catch
            {
                return "";
            }
        }

        private static string GetComponentTypes(object obj)
        {
            try
            {
                if (obj is MonoBehaviour mb && mb.gameObject != null)
                {
                    var components = mb.gameObject.GetComponents<MonoBehaviour>();
                    return string.Join(", ", Array.ConvertAll(components, c => c.GetType().Name));
                }

                return obj?.GetType().Name ?? "";
            }
            catch
            {
                return "";
            }
        }

        #endregion

        private struct DeathAnalysis
        {
            public string ObjectType;
            public string ObjectName;
            public string ObjectTag;
            public string MethodName;
            public string LocationContext;
            public string ComponentTypes;

            public override string ToString()
            {
                return $"Type={ObjectType}, Name={ObjectName}, Tag={ObjectTag}, Method={MethodName}, Components={ComponentTypes}";
            }
        }
    }

    // Extension methods for LINQ-like functionality
    internal static class ArrayExtensions
    {
        public static bool Any<T>(this T[] array, Func<T, bool> predicate)
        {
            foreach (var item in array)
            {
                if (predicate(item))
                    return true;
            }
            return false;
        }
    }
}