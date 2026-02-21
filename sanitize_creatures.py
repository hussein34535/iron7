import os

file_path = r"c:\Users\husso\Downloads\Compressed\CardWars-main\CardWars-main\Assets\StreamingAssets\Blueprints\db_Creatures.json"

faction_map = {
    "Plains": "Aether",
    "Corn": "Solar",
    "Cotton": "Biolume",
    "Sand": "Iron",
    "Swamp": "Overgrowth",
    "Universal": "CoreAlloy"
}

# Specific high-priority replacements
specific_replacements = {
    "AncientScholar": "CircuitWeaver",
    "AngelEye": "GuardianDrone",
    "SgtMushroom": "SporeCommander",
    "HuskerKnight": "SolarVanguard",
    "CoolDog": "ThermalRover",
    "Pig": "PIG_Unit",
    "StrawberryButt": "PulsePiston",
    "Finn": "Zayed",
    "Jake": "Byte",
    "BMO": "DATNode",
    "PrincessBubblegum": "HighArchitect",
    "Marceline": "AbyssalHarmonic",
    "IceKing": "CryoProcessor",
}

if os.path.exists(file_path):
    with open(file_path, 'r', encoding='utf-8') as f:
        content = f.read()

    # 1. Replace Factions (literal strings like '"Faction":"Plains"')
    for old, new in faction_map.items():
        content = content.replace(f'"Faction":"{old}"', f'"Faction":"{new}"')

    # 2. Replace specific IDs and ObjectNames
    # We target common suffixes too
    suffixes = {
        "Angel": "Sentinel",
        "Knight": "Vanguard",
        "Archer": "Unit",
        "Scholar": "Processor",
        "Wizard": "Architect",
        "Witch": "Weaver",
        "Dog": "Rover",
        "Bat": "Scout",
        "Bird": "Aero",
        "Worm": "Scavenger",
        "Slime": "Corroder",
        "Ghost": "Pulser",
        "Devil": "Glitched",
    }

    # Order matters: specific first, then generic suffixes
    for old, new in specific_replacements.items():
        content = content.replace(old, new)

    for old, new in suffixes.items():
        content = content.replace(old, new)

    with open(file_path, 'w', encoding='utf-8') as f:
        f.write(content)
    print("Creature sanitization complete.")
else:
    print(f"File not found: {file_path}")
