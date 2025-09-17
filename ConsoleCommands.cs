using System;
using System.Collections.Generic;
using UnityEngine;

namespace SilkIssueReporter
{
    public class ConsoleCommands : MonoBehaviour
    {
        private DeathTracker deathTracker;
        private StatisticsViewer statisticsViewer;
        private bool consoleEnabled = false;

        public void Initialize(DeathTracker tracker)
        {
            deathTracker = tracker;
            statisticsViewer = new StatisticsViewer(tracker);
            
            SilkIssueReporterPlugin.Logger.LogInfo("Console commands initialized. Use F1 to toggle console.");
        }

        private void Update()
        {
            // Toggle console with F1
            if (Input.GetKeyDown(KeyCode.F1))
            {
                ToggleConsole();
            }

            // Quick stats with F2
            if (Input.GetKeyDown(KeyCode.F2))
            {
                ShowQuickStats();
            }

            // Full report with F3
            if (Input.GetKeyDown(KeyCode.F3))
            {
                ShowFullReport();
            }

            // Skill issue analysis with F4
            if (Input.GetKeyDown(KeyCode.F4))
            {
                ShowSkillIssueAnalysis();
            }
        }

        private void ToggleConsole()
        {
            consoleEnabled = !consoleEnabled;
            SilkIssueReporterPlugin.Logger.LogInfo($"Console {(consoleEnabled ? "enabled" : "disabled")}");
            
            if (consoleEnabled)
            {
                ShowHelp();
            }
        }

        private void ShowHelp()
        {
            var help = @"
=== SILK ISSUE REPORTER CONSOLE ===
F1 - Toggle this console
F2 - Quick death statistics
F3 - Full statistics report
F4 - Skill issue analysis
====================================";
            
            SilkIssueReporterPlugin.Logger.LogInfo(help);
        }

        private void ShowQuickStats()
        {
            try
            {
                var stats = deathTracker.GetStatistics();
                
                SilkIssueReporterPlugin.Logger.LogInfo($"=== QUICK STATS ===");
                SilkIssueReporterPlugin.Logger.LogInfo($"Total deaths: {stats.TotalDeathsAllSaves}");
                SilkIssueReporterPlugin.Logger.LogInfo($"Active saves: {stats.SaveFileStats.Count}");
                
                foreach (var save in stats.SaveFileStats)
                {
                    SilkIssueReporterPlugin.Logger.LogInfo($"{save.Key}: {save.Value.TotalDeaths} deaths");
                }
                SilkIssueReporterPlugin.Logger.LogInfo($"==================");
            }
            catch (Exception ex)
            {
                SilkIssueReporterPlugin.Logger.LogError($"Error showing quick stats: {ex}");
            }
        }

        private void ShowFullReport()
        {
            statisticsViewer.LogCurrentStatistics();
        }

        private void ShowSkillIssueAnalysis()
        {
            statisticsViewer.LogSkillIssueAnalysis();
        }

        // Manual death recording for testing
        public void RecordTestDeath(DeathCause cause, string location = "Test Location")
        {
            if (deathTracker != null)
            {
                deathTracker.RecordDeath(cause, location, "Manual test death");
                SilkIssueReporterPlugin.Logger.LogInfo($"Test death recorded: {cause} at {location}");
            }
        }

        private void OnGUI()
        {
            if (!consoleEnabled) return;

            // Simple overlay with key mappings
            GUI.Box(new Rect(10, 10, 300, 120), "Silk Issue Reporter Console");
            GUI.Label(new Rect(20, 30, 280, 20), "F1 - Toggle Console");
            GUI.Label(new Rect(20, 50, 280, 20), "F2 - Quick Stats");
            GUI.Label(new Rect(20, 70, 280, 20), "F3 - Full Report");
            GUI.Label(new Rect(20, 90, 280, 20), "F4 - Skill Issue Analysis");

            // Test buttons for development
            if (GUI.Button(new Rect(20, 110, 100, 20), "Test Spike Death"))
            {
                RecordTestDeath(DeathCause.Spikes);
            }
        }
    }
}