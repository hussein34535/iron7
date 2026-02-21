import os

file_path = r"c:\Users\husso\Downloads\Compressed\CardWars-main\CardWars-main\Assets\StreamingAssets\Blueprints\db_Quest.json"

replacements = {
    # Opponents
    '"Opponent": "Finn"': '"Opponent": "Zayed"',
    '"Opponent":"Finn"': '"Opponent":"Zayed"',
    '"Opponent": "Jake"': '"Opponent": "Byte"',
    '"Opponent":"Jake"': '"Opponent":"Byte"',
    '"Opponent": "BMO"': '"Opponent": "DAT-Node"',
    '"Opponent":"BMO"': '"Opponent":"DAT-Node"',
    '"Opponent": "PrincessBubblegum"': '"Opponent": "HighArchitect"',
    '"Opponent":"PrincessBubblegum"': '"Opponent":"HighArchitect"',
    '"Opponent": "IceKing"': '"Opponent": "CryoProcessor"',
    '"Opponent":"IceKing"': '"Opponent":"CryoProcessor"',
    '"Opponent": "Marceline"': '"Opponent": "AbyssalHarmonic"',
    '"Opponent":"Marceline"': '"Opponent":"AbyssalHarmonic"',
    '"Opponent": "FlamePrincess"': '"Opponent": "ThermalCore"',
    '"Opponent":"FlamePrincess"': '"Opponent":"ThermalCore"',
    '"Opponent": "LumpySpacePrincess"': '"Opponent": "CloudCompute"',
    '"Opponent":"LumpySpacePrincess"': '"Opponent":"CloudCompute"',
    '"Opponent": "EarlOfLemongrab"': '"Opponent": "GlitchRegent"',
    '"Opponent":"EarlOfLemongrab"': '"Opponent":"GlitchRegent"',
    
    # LeaderIDs
    '"LeaderID": "Leader_Finn"': '"LeaderID": "Leader_Zayed"',
    '"LeaderID":"Leader_Finn"': '"LeaderID":"Leader_Zayed"',
    '"LeaderID": "Leader_Jake"': '"LeaderID": "Leader_Byte"',
    '"LeaderID":"Leader_Jake"': '"LeaderID":"Leader_Byte"',
    '"LeaderID": "Leader_BMO"': '"LeaderID": "Leader_DATNode"',
    '"LeaderID":"Leader_BMO"': '"LeaderID":"Leader_DATNode"',
    '"LeaderID": "Leader_PrincessBubblegum"': '"LeaderID": "Leader_HighArchitect"',
    '"LeaderID":"Leader_PrincessBubblegum"': '"LeaderID":"Leader_HighArchitect"',
    '"LeaderID": "Leader_IceKing"': '"LeaderID": "Leader_CryoProcessor"',
    '"LeaderID":"Leader_IceKing"': '"LeaderID":"Leader_CryoProcessor"',
    '"LeaderID": "Leader_Marceline"': '"LeaderID": "Leader_AbyssalHarmonic"',
    '"LeaderID":"Leader_Marceline"': '"LeaderID":"Leader_AbyssalHarmonic"',
    
    # Super Variants
    '"LeaderID": "Leader_SuperFinnDoctor"': '"LeaderID": "Leader_PrimeZayed"',
    '"LeaderID": "Leader_SuperJake"': '"LeaderID": "Leader_PrimeByte"',
    '"LeaderID": "Leader_SuperBMO"': '"LeaderID": "Leader_PrimeDATNode"',
    '"LeaderID": "Leader_SuperPrincessBubblegum"': '"LeaderID": "Leader_PrimeHighArchitect"',
    '"LeaderID": "Leader_SuperMarceline"': '"LeaderID": "Leader_PrimeAbyssalHarmonic"',
    '"LeaderID": "Leader_SuperIceKing"': '"LeaderID": "Leader_PrimeCryoProcessor"',
    
    # Leaders Awarded / Stamina Awarded
    '"LeaderAwarded": "Leader_Finn"': '"LeaderAwarded": "Leader_Zayed"',
    '"LeaderAwarded": "Leader_Jake"': '"LeaderAwarded": "Leader_Byte"',
    '"LeaderAwarded": "Leader_BMO"': '"LeaderAwarded": "Leader_DATNode"',
    
    # Environments
    '"LevelName": "!!LEVEL_TREEHOUSE"': '"LevelName": "!!LEVEL_IRONFORT"',
    '"LevelPrefab": "TreeFort"': '"LevelPrefab": "IronFort"',
    '"Environment": "TreeFort"': '"Environment": "IronFort"',
}

if os.path.exists(file_path):
    with open(file_path, 'r', encoding='utf-8') as f:
        content = f.read()
    
    for old, new in replacements.items():
        content = content.replace(old, new)
    
    with open(file_path, 'w', encoding='utf-8') as f:
        f.write(content)
    print("Sanitization complete.")
else:
    print(f"File not found: {file_path}")
