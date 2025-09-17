using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BepInEx.Logging;

namespace SilkIssueReporter
{
    public class StatisticsViewer
    {
        private readonly DeathTracker deathTracker;
        private readonly ManualLogSource logger;

        public StatisticsViewer(DeathTracker tracker)
        {
            deathTracker = tracker;
            logger = SilkIssueReporterPlugin.Logger;
        }

        public void LogCurrentStatistics(string saveSlot = null)
        {
            try
            {
                var stats = deathTracker.GetStatistics();
                var report = GenerateStatisticsReport(stats, saveSlot);
                
                logger.LogInfo("=== SILK ISSUE REPORTER STATISTICS ===");
                logger.LogInfo(report);
                logger.LogInfo("=====================================");
            }
            catch (Exception ex)
            {
                logger.LogError($"Error generating statistics report: {ex}");
            }
        }

        public string GenerateStatisticsReport(DeathStatistics stats, string specificSaveSlot = null)
        {
            var report = new StringBuilder();
            
            report.AppendLine($"Statistics generated on: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            report.AppendLine($"Mod version: {stats.ModVersion}");
            report.AppendLine($"Tracking started: {stats.StatisticsStarted:yyyy-MM-dd HH:mm:ss}");
            report.AppendLine();
            
            if (specificSaveSlot != null && stats.SaveFileStats.ContainsKey(specificSaveSlot))
            {
                // Show statistics for specific save slot
                GenerateSaveSlotReport(report, specificSaveSlot, stats.SaveFileStats[specificSaveSlot]);
            }
            else
            {
                // Show statistics for all save slots
                report.AppendLine($"Total deaths across all saves: {stats.TotalDeathsAllSaves}");
                report.AppendLine($"Active save slots: {stats.SaveFileStats.Count}");
                report.AppendLine();

                foreach (var saveSlot in stats.SaveFileStats)
                {
                    GenerateSaveSlotReport(report, saveSlot.Key, saveSlot.Value);
                    report.AppendLine();
                }
            }

            return report.ToString();
        }

        private void GenerateSaveSlotReport(StringBuilder report, string saveSlot, SaveFileDeathData data)
        {
            report.AppendLine($"=== {saveSlot} ===");
            report.AppendLine($"Total deaths: {data.TotalDeaths}");
            
            if (data.FirstDeath != DateTime.MinValue)
                report.AppendLine($"First death: {data.FirstDeath:yyyy-MM-dd HH:mm:ss}");
            
            if (data.LastDeath != DateTime.MinValue)
                report.AppendLine($"Last death: {data.LastDeath:yyyy-MM-dd HH:mm:ss}");
            
            report.AppendLine();

            // Death causes breakdown
            if (data.DeathCounts.Any())
            {
                report.AppendLine("Deaths by cause:");
                var sortedCauses = data.DeathCounts
                    .OrderByDescending(x => x.Value)
                    .ThenBy(x => x.Key.GetDisplayName());

                foreach (var cause in sortedCauses)
                {
                    double percentage = (double)cause.Value / data.TotalDeaths * 100;
                    report.AppendLine($"  {cause.Key.GetDisplayName()}: {cause.Value} ({percentage:F1}%)");
                }
                report.AppendLine();
            }

            // Category breakdown
            GenerateCategoryBreakdown(report, data);

            // Location breakdown
            if (data.LocationDeaths.Any())
            {
                report.AppendLine("Deaths by location:");
                var sortedLocations = data.LocationDeaths
                    .OrderByDescending(x => x.Value.Values.Sum())
                    .Take(10); // Show top 10 locations

                foreach (var location in sortedLocations)
                {
                    int locationTotal = location.Value.Values.Sum();
                    double percentage = (double)locationTotal / data.TotalDeaths * 100;
                    report.AppendLine($"  {location.Key}: {locationTotal} ({percentage:F1}%)");
                    
                    // Show top causes in this location
                    var topCauses = location.Value
                        .OrderByDescending(x => x.Value)
                        .Take(3);
                    
                    foreach (var cause in topCauses)
                    {
                        report.AppendLine($"    - {cause.Key.GetDisplayName()}: {cause.Value}");
                    }
                }
                report.AppendLine();
            }

            // Recent deaths
            if (data.DeathHistory.Any())
            {
                report.AppendLine("Recent deaths (last 5):");
                var recentDeaths = data.DeathHistory
                    .OrderByDescending(x => x.Timestamp)
                    .Take(5);

                foreach (var death in recentDeaths)
                {
                    report.AppendLine($"  {death.Timestamp:MM-dd HH:mm} - {death.Cause.GetDisplayName()} at {death.Location}");
                }
            }
        }

        private void GenerateCategoryBreakdown(StringBuilder report, SaveFileDeathData data)
        {
            if (!data.DeathCounts.Any())
                return;

            var environmentalDeaths = data.DeathCounts
                .Where(x => x.Key.IsEnvironmental())
                .Sum(x => x.Value);

            var enemyDeaths = data.DeathCounts
                .Where(x => x.Key.IsEnemy())
                .Sum(x => x.Value);

            var bossDeaths = data.DeathCounts
                .Where(x => x.Key.IsBoss())
                .Sum(x => x.Value);

            var otherDeaths = data.TotalDeaths - environmentalDeaths - enemyDeaths - bossDeaths;

            if (data.TotalDeaths > 0)
            {
                report.AppendLine("Deaths by category:");
                
                if (environmentalDeaths > 0)
                {
                    double envPercentage = (double)environmentalDeaths / data.TotalDeaths * 100;
                    report.AppendLine($"  Environmental: {environmentalDeaths} ({envPercentage:F1}%)");
                }
                
                if (enemyDeaths > 0)
                {
                    double enemyPercentage = (double)enemyDeaths / data.TotalDeaths * 100;
                    report.AppendLine($"  Enemies: {enemyDeaths} ({enemyPercentage:F1}%)");
                }
                
                if (bossDeaths > 0)
                {
                    double bossPercentage = (double)bossDeaths / data.TotalDeaths * 100;
                    report.AppendLine($"  Bosses: {bossDeaths} ({bossPercentage:F1}%)");
                }
                
                if (otherDeaths > 0)
                {
                    double otherPercentage = (double)otherDeaths / data.TotalDeaths * 100;
                    report.AppendLine($"  Other: {otherDeaths} ({otherPercentage:F1}%)");
                }
                
                report.AppendLine();
            }
        }

        public void LogSkillIssueAnalysis()
        {
            try
            {
                var stats = deathTracker.GetStatistics();
                var analysis = new StringBuilder();
                
                analysis.AppendLine("=== SKILL ISSUE ANALYSIS ===");
                
                foreach (var saveSlot in stats.SaveFileStats)
                {
                    AnalyzeSaveSlotSkillIssues(analysis, saveSlot.Key, saveSlot.Value);
                }
                
                logger.LogInfo(analysis.ToString());
            }
            catch (Exception ex)
            {
                logger.LogError($"Error generating skill issue analysis: {ex}");
            }
        }

        private void AnalyzeSaveSlotSkillIssues(StringBuilder analysis, string saveSlot, SaveFileDeathData data)
        {
            analysis.AppendLine($"\n{saveSlot} Skill Issues:");
            
            if (data.TotalDeaths == 0)
            {
                analysis.AppendLine("  No skill issues detected! Perfect performance!");
                return;
            }

            // Identify biggest skill issues
            var topCause = data.DeathCounts.OrderByDescending(x => x.Value).FirstOrDefault();
            if (topCause.Key != DeathCause.Unknown)
            {
                analysis.AppendLine($"  Biggest skill issue: {topCause.Key.GetDisplayName()} ({topCause.Value} deaths)");
            }

            // Environmental deaths suggest movement issues
            var envDeaths = data.DeathCounts.Where(x => x.Key.IsEnvironmental()).Sum(x => x.Value);
            if (envDeaths > data.TotalDeaths * 0.6) // More than 60% environmental
            {
                analysis.AppendLine($"  Movement skill issue detected: {envDeaths}/{data.TotalDeaths} environmental deaths");
            }

            // Boss deaths are normal, but excessive boss deaths suggest pattern recognition issues
            var bossDeaths = data.DeathCounts.Where(x => x.Key.IsBoss()).Sum(x => x.Value);
            if (bossDeaths > 50) // Arbitrary threshold
            {
                analysis.AppendLine($"  Boss pattern recognition needs work: {bossDeaths} boss deaths");
            }
        }
    }
}