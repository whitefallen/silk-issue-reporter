# Silk Issue Reporter

A comprehensive Hollow Knight Silksong Mod that tracks where your skill issues are present - bosses, environments, enemies. If you can die from it - we can track it!

## Features

- **Comprehensive Death Tracking**: Automatically detects and categorizes all deaths
- **Per-Savefile Statistics**: Maintains separate statistics for each save slot
- **Environmental Hazard Detection**: Tracks deaths from spikes, acid, magma, cold, electricity, and more
- **Enemy Classification**: Categorizes deaths by enemy types (basic, flying, elite, bosses, critters)
- **Location Tracking**: Records where each death occurred
- **Persistent Storage**: All data saved in JSON format for easy analysis
- **Real-time Statistics**: View your death stats anytime with hotkeys
- **Skill Issue Analysis**: Get insights into your most problematic death causes

## Installation

1. Install [BepInEx 5.4.21](https://github.com/BepInEx/BepInEx/releases) for Hollow Knight Silksong
2. Download the latest release of Silk Issue Reporter
3. Extract `SilkIssueReporter.dll` to `BepInEx/plugins/`
4. Launch Hollow Knight Silksong

## Usage

### Automatic Tracking
The mod automatically starts tracking deaths as soon as you load into the game. No configuration needed!

### Hotkeys (In-Game)
- **F1**: Toggle console overlay
- **F2**: Show quick death statistics 
- **F3**: Show full statistics report
- **F4**: Show skill issue analysis

### Statistics Categories

#### Environmental Deaths
- Spikes
- Acid
- Magma/Lava  
- Cold/Freezing
- Poison
- Electricity
- Fall Damage
- Drowning
- Thorns
- Explosions
- Traps

#### Enemy Deaths
- Basic Enemies
- Flying Enemies
- Ground Enemies
- Elite Enemies
- Mini Bosses
- Critters/Insects

#### Boss Deaths
- Regular Bosses
- Final Bosses
- Secret Bosses

### Data Storage

Death statistics are automatically saved to:
```
BepInEx/config/SilkIssueReporter/death_statistics.json
```

The data includes:
- Death counts by cause and location
- Complete death history with timestamps
- Per-savefile breakdowns
- Total statistics across all saves

### Example Statistics Output

```
=== SaveSlot_1 ===
Total deaths: 247

Deaths by cause:
  Spikes: 89 (36.0%)
  Basic Enemy: 45 (18.2%)
  Boss: 32 (13.0%)
  Acid: 28 (11.3%)
  Fall Damage: 21 (8.5%)

Deaths by category:
  Environmental: 138 (55.9%)
  Enemies: 77 (31.2%)
  Bosses: 32 (13.0%)

Deaths by location:
  Crystal_Caves: 67 (27.1%)
    - Spikes: 45
    - Acid: 22
  Boss_Arena_1: 32 (13.0%)
    - Boss: 32
```

## Development

### Building from Source

1. Clone the repository
2. Install .NET SDK
3. Run `dotnet build`

### Modifying Death Categories

Edit `DeathStatistics.cs` to add new death causes or modify categorization logic.

### Extending Detection

The `DeathDetector.cs` class handles automatic death cause detection. You can extend the `DetectHazardType()` method to recognize new game objects.

## Technical Details

- **Framework**: BepInEx 5.4.21+
- **Target**: .NET Standard 2.0
- **Dependencies**: Newtonsoft.Json, HarmonyX
- **Game Compatibility**: Hollow Knight Silksong (when released)

### Death Detection Methods

The mod uses a multi-layered approach based on established Hollow Knight modding patterns:

1. **Primary: Silksong-Specific Detection** - Uses actual game systems for accurate death tracking
   - **Health Manager Patches**: Hooks into the game's health management system
   - **Hazard Enum Detection**: Reads environmental hazard data from game enums
   - **PlayMaker FSM Integration**: Extracts enemy attack data from Finite State Machines
   - Based on proven patterns from existing Hollow Knight mods

2. **Secondary: Generic Harmony Patching** - Fallback system for unknown scenarios
   - Automatically finds and patches methods with names like "Die", "Death", "Kill", "TakeDamage"
   - Uses intelligent inference system to categorize death causes dynamically
   - Extracts death cause information from method context and parameters

3. **Intelligent Death Cause Inference** - AI-powered categorization system
   - Analyzes object names, types, tags, and method contexts using pattern recognition
   - Uses regex-based environmental and enemy detection without hardcoded lookup tables
   - Automatically categorizes death sources into environmental hazards, enemy types, and boss battles
   - Learns from object component analysis and location context

4. **Fallback: Collision Detection** - MonoBehaviour components for real-time collision monitoring
   - Used when Harmony patching fails or as supplementary detection
   - Monitors player collisions with hazardous objects
   - Detects environmental deaths through Unity's physics system

This approach leverages the established architecture of Hollow Knight/Silksong, using the game's native data structures (enums for hazards, FSMs for enemies) for maximum accuracy and compatibility.

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## License

MIT License - see LICENSE file for details

## Acknowledgments

- Team Cherry for creating Hollow Knight Silksong
- BepInEx team for the modding framework
- The Hollow Knight modding community

## Support

If you encounter issues:
1. Check the BepInEx console for error messages
2. Verify your BepInEx installation
3. Report bugs with your log files and system information

---

*Remember: Every death is a learning opportunity! Let Silk Issue Reporter help you identify your skill gaps and improve your gameplay.*
