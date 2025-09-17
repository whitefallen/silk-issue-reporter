# Silk Issue Reporter - Configuration

This mod automatically tracks your death statistics in Hollow Knight Silksong. All data is saved to JSON files in your BepInEx config directory.

## Settings

The mod currently has no user-configurable settings. It automatically:

- Tracks deaths by cause (spikes, enemies, bosses, etc.)
- Records death locations
- Maintains per-savefile statistics
- Saves data persistently

## Data Location

Death statistics are saved to:
`BepInEx/config/SilkIssueReporter/death_statistics.json`

## Statistics Categories

### Environmental Deaths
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

### Enemy Deaths
- Basic Enemies
- Flying Enemies
- Ground Enemies
- Elite Enemies
- Mini Bosses
- Critters/Insects

### Boss Deaths
- Regular Bosses
- Final Bosses
- Secret Bosses

The mod will attempt to automatically categorize deaths based on the game objects and collision events that cause them.