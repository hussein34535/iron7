import json
import os

base_dir = r'c:\Users\husso\Downloads\Compressed\CardWars-main\CardWars-main\Assets\StreamingAssets\Blueprints'

# Comprehensive mapping including advanced aliases found in db_Quest.json
char_mapping = {
    "Finn": "Zayed",
    "Jake": "Byte",
    "PrincessBubblegum": "Neoma",
    "Marceline": "Vesper",
    "BMO": "DAT-Node",
    "LumpySpacePrincess": "Aura",
    "EarlOfLemongrab": "Arbiter",
    "IceKing": "FrostEngine",
    "LadyRainicorn": "Chromalink",
    "RicardioHeartGuy": "VortexCore",
    "HunsonAbadeer": "TheOverlord",
    "Gunter": "Pebble",
    "GunterFC": "PebbleFC",
    "DrDonut": "BioArchitect",
    "FlamePrincess": "ScorchEmpress",
    "Ash": "ShadowStalker",
    "FinnDoctor": "ZayedDoctor",
    "FinnPajama": "ZayedPajama",
    "MagicMan": "RogueProtocol",
    "PeppermintButler": "Cortex",
    "CinamonBunn": "Relic",
    "GhostJake": "ByteGhost",
    "JakeGhost": "ByteGhost",
    "FinnSweater": "ZayedSweater",
    "BMOSweater": "DAT-NodeSweater",
    "JakeSweater": "ByteSweater",
    "IceKingSweater": "FrostEngineSweater",
    "LumpySpacePrincessSweater": "AuraSweater",
    "PrincessBubblegumSweater": "NeomaSweater",
    "IceKingValentine": "FrostEngineValentine",
    # Advanced Aliases used in some quests
    "CryoProcessor": "FrostEngine",
    "ThermalCore": "ScorchEmpress",
    "CloudCompute": "Neoma",
    "GlitchRegent": "RogueProtocol",
    "HighArchitect": "Arbiter",
    "AbyssalHarmonic": "Vesper"
}

def sync_character_ids(filename):
    path = os.path.join(base_dir, filename)
    if not os.path.exists(path): return
    
    with open(path, 'r', encoding='utf-8') as f:
        data = json.load(f)
    
    changed = False
    for entry in data:
        fields_to_check = ['Opponent', 'CharacterID', 'OpponentCharacters', 'Character', 'LeaderID', 'QuestID']
        
        for field in fields_to_check:
            val = entry.get(field)
            if not val: continue
            
            if isinstance(val, str):
                if val in char_mapping:
                    entry[field] = char_mapping[val]
                    changed = True
            elif isinstance(val, list):
                for i in range(len(val)):
                    if val[i] in char_mapping:
                        val[i] = char_mapping[val[i]]
                        changed = True
                        
    if changed:
        with open(path, 'w', encoding='utf-8') as f:
            json.dump(data, f, indent='\t')
        print(f"Updated character IDs in {filename}")

targets = [
    'db_Quest.json', 
    'db_Leaders.json', 
    'db_Tournament.json', 
    'db_DailyGift.json'
]

for target in targets:
    sync_character_ids(target)

print("Character ID Synchronization (with Aliases) Complete.")
