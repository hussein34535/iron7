import os

# Files to sanitize
files = [
    r"c:\Users\husso\Downloads\Compressed\CardWars-main\CardWars-main\Assets\StreamingAssets\Blueprints\db_Buildings.json",
    r"c:\Users\husso\Downloads\Compressed\CardWars-main\CardWars-main\Assets\StreamingAssets\Blueprints\db_Spells.json"
]

# Mapping rules
replacements = {
    # Buildings -> Modules
    "Building": "Module",
    "Castle": "Fortress",
    "Pyramidia": "SolarPylon",
    "Pyramid": "Pylon",
    "Cave": "Bunker",
    "Tower": "Relay",
    "Obelisx": "PylonVengeance",
    "PalaceOfBone": "ScrapPalace",
    "SchoolHouse": "ProcessingPlant",
    "SiloOfTruth": "DataSilo",
    "HauntedWindmill": "ClockworkTurbine",
    "SunPyramid": "HeliosRelay",
    
    # Spells -> Protocols
    "Spell": "Protocol",
    "BananaButt": "SystemWipe",
    "CoughSyrup": "OverdriveLubricant",
    "HotDogRain": "ScrapHail",
    "CrystalBall": "NeuralLink",
    "Banana": "System",
    "CerebralBloodstorm": "DataStorm",
    "DaggerStorm": "PulseEdge",
    "FountainOfForgiveness": "RebootSequence",
    "Migraine": "MemoryLeak",
    "PieStorm": "NanoStorm",
    "PsychicTempest": "LogicTempest",
    "WizardRawk": "ArchitectFlux",
    "MagicSeeds": "LogicSeeds",
}

for file_path in files:
    if os.path.exists(file_path):
        with open(file_path, 'r', encoding='utf-8') as f:
            content = f.read()
        
        for old, new in replacements.items():
            content = content.replace(old, new)
        
        with open(file_path, 'w', encoding='utf-8') as f:
            f.write(content)
        print(f"Sanitized: {os.path.basename(file_path)}")
    else:
        print(f"File not found: {file_path}")
