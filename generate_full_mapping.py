import json
import os

# Paths
creatures_path = r"c:\Users\husso\Downloads\Compressed\CardWars-main\CardWars-main\Assets\StreamingAssets\Blueprints\db_Creatures.json"
buildings_path = r"c:\Users\husso\Downloads\Compressed\CardWars-main\CardWars-main\Assets\StreamingAssets\Blueprints\db_Buildings.json"
spells_path = r"c:\Users\husso\Downloads\Compressed\CardWars-main\CardWars-main\Assets\StreamingAssets\Blueprints\db_Spells.json"

mapping = {}

def add_to_mapping(file_path, prefix_old, key_prefix):
    if not os.path.exists(file_path):
        print(f"File not found: {file_path}")
        return
    with open(file_path, 'r', encoding='utf-8') as f:
        data = json.load(f)
        for entry in data:
            new_id = entry.get("ID")
            loc_name = entry.get("Name", "")
            if loc_name.startswith(key_prefix):
                old_name_raw = loc_name.replace(key_prefix, "")
                # Convert OLD_NAME to OldName if necessary? 
                # Wait, db_Decks.json uses MixedCase like "Creature_AngelEye"
                # But !!CREATURE_NAME_ANGELEYE is all caps.
                # I need to handle the case sensitivity carefully.
                # Let's try to match it against Decks entries.
                mapping[prefix_old + "_" + old_name_raw] = new_id

# Building the mapping
add_to_mapping(creatures_path, "Creature", "!!CREATURE_NAME_")
add_to_mapping(buildings_path, "Building", "!!BUILDING_NAME_")
add_to_mapping(spells_path, "Spell", "!!SPELL_NAME_")

# Case correction:
# The Decks use MixedCase (e.g. Creature_AngelEye) but the loc keys are ALLCAPS.
# I should probably do a case-insensitive replacement or normalize the mapping.
# Actually, let's see if I can find the original casing.
# Wait, I don't have the original files anymore. 
# But I can probably guess or use regex to replace.

output_mapping_path = "full_id_mapping.json"
with open(output_mapping_path, 'w', encoding='utf-8') as f:
    json.dump(mapping, f, indent=4)

print(f"Mapping generated with {len(mapping)} entries.")
