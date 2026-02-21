import json
import os

base_dir = r'c:\Users\husso\Downloads\Compressed\CardWars-main\CardWars-main\Assets\StreamingAssets\Blueprints'

mapping = {
    "Creature_NiceBird": "Creature_NiceAero",
    "Creature_HateBird": "Creature_HateAero",
    "Creature_VampGhost": "Creature_VampPulser",
    "Building_GhostCastle": "Module_GhostFortress",
    "Building_SunPyramid": "Module_SunPylon",
    "Building_ShadowPyramid": "Module_ShadowPylon",
    "Building_HauntedWindmill": "Module_ClockworkTurbine",
    "Creature_XMAS_BlueSlimey": "Creature_XMAS_BlueCorrodery",
}

# Prefix mappings
# We apply these cautiously in the loop
def sync_decks():
    path = os.path.join(base_dir, 'db_Decks.json')
    if not os.path.exists(path): return
    
    with open(path, 'r', encoding='utf-8') as f:
        data = json.load(f)
    
    changed = False
    for entry in data:
        cid = entry.get('Cards', '')
        if not cid: continue
        
        new_cid = cid
        # Check specific mapping first
        if cid in mapping:
            new_cid = mapping[cid]
        # Then prefix mappings
        elif cid.startswith('Spell_'):
            new_cid = cid.replace('Spell_', 'Protocol_')
        elif cid.startswith('Building_'):
            new_cid = cid.replace('Building_', 'Module_')
        
        if new_cid != cid:
            entry['Cards'] = new_cid
            changed = True
            
    if changed:
        with open(path, 'w', encoding='utf-8') as f:
            json.dump(data, f, indent='\t')
        print('Updated db_Decks.json card IDs')

sync_decks()
