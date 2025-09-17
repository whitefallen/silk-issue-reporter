using System;
using System.Collections.Generic;

namespace SilkIssueReporter
{
    public enum DeathCause
    {
        // Environment hazards
        Spikes,
        Acid,
        Magma,
        Cold,
        Poison,
        Electricity,
        FallingDamage,
        Drowning,
        Thorns,
        
        // Enemies
        BasicEnemy,
        FlyingEnemy,
        GroundEnemy,
        EliteEnemy,
        MiniBoss,
        
        // Bosses
        Boss,
        FinalBoss,
        SecretBoss,
        
        // Critters and small creatures
        Critters,
        Insects,
        
        // Other causes
        Explosion,
        Trap,
        Unknown,
        Other
    }

    [Serializable]
    public class DeathRecord
    {
        public DateTime Timestamp { get; set; }
        public DeathCause Cause { get; set; }
        public string Location { get; set; }
        public string AdditionalInfo { get; set; }
        public string EnemyName { get; set; }
        public string EnvironmentType { get; set; }
    }

    [Serializable]
    public class SaveFileDeathData
    {
        public Dictionary<DeathCause, int> DeathCounts { get; set; } = new Dictionary<DeathCause, int>();
        public Dictionary<string, Dictionary<DeathCause, int>> LocationDeaths { get; set; } = new Dictionary<string, Dictionary<DeathCause, int>>();
        public List<DeathRecord> DeathHistory { get; set; } = new List<DeathRecord>();
        public int TotalDeaths { get; set; } = 0;
        public DateTime FirstDeath { get; set; } = DateTime.MinValue;
        public DateTime LastDeath { get; set; } = DateTime.MinValue;
    }

    [Serializable]
    public class DeathStatistics
    {
        public Dictionary<string, SaveFileDeathData> SaveFileStats { get; set; } = new Dictionary<string, SaveFileDeathData>();
        public int TotalDeathsAllSaves { get; set; } = 0;
        public DateTime StatisticsStarted { get; set; } = DateTime.Now;
        public string ModVersion { get; set; } = SilkIssueReporterPlugin.PluginVersion;
    }

    public static class DeathCauseExtensions
    {
        public static string GetDisplayName(this DeathCause cause)
        {
            return cause switch
            {
                DeathCause.Spikes => "Spikes",
                DeathCause.Acid => "Acid",
                DeathCause.Magma => "Magma/Lava",
                DeathCause.Cold => "Cold/Freezing",
                DeathCause.Poison => "Poison",
                DeathCause.Electricity => "Electricity",
                DeathCause.FallingDamage => "Fall Damage",
                DeathCause.Drowning => "Drowning",
                DeathCause.Thorns => "Thorns",
                DeathCause.BasicEnemy => "Basic Enemy",
                DeathCause.FlyingEnemy => "Flying Enemy",
                DeathCause.GroundEnemy => "Ground Enemy",
                DeathCause.EliteEnemy => "Elite Enemy",
                DeathCause.MiniBoss => "Mini Boss",
                DeathCause.Boss => "Boss",
                DeathCause.FinalBoss => "Final Boss",
                DeathCause.SecretBoss => "Secret Boss",
                DeathCause.Critters => "Critters",
                DeathCause.Insects => "Insects",
                DeathCause.Explosion => "Explosion",
                DeathCause.Trap => "Trap",
                DeathCause.Unknown => "Unknown",
                DeathCause.Other => "Other",
                _ => cause.ToString()
            };
        }

        public static bool IsEnvironmental(this DeathCause cause)
        {
            return cause == DeathCause.Spikes ||
                   cause == DeathCause.Acid ||
                   cause == DeathCause.Magma ||
                   cause == DeathCause.Cold ||
                   cause == DeathCause.Poison ||
                   cause == DeathCause.Electricity ||
                   cause == DeathCause.FallingDamage ||
                   cause == DeathCause.Drowning ||
                   cause == DeathCause.Thorns ||
                   cause == DeathCause.Explosion ||
                   cause == DeathCause.Trap;
        }

        public static bool IsEnemy(this DeathCause cause)
        {
            return cause == DeathCause.BasicEnemy ||
                   cause == DeathCause.FlyingEnemy ||
                   cause == DeathCause.GroundEnemy ||
                   cause == DeathCause.EliteEnemy ||
                   cause == DeathCause.MiniBoss ||
                   cause == DeathCause.Critters ||
                   cause == DeathCause.Insects;
        }

        public static bool IsBoss(this DeathCause cause)
        {
            return cause == DeathCause.Boss ||
                   cause == DeathCause.FinalBoss ||
                   cause == DeathCause.SecretBoss;
        }
    }
}