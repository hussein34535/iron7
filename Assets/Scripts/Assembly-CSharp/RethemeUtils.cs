using System;
using System.Collections.Generic;

public static class RethemeUtils
{
    private static readonly Dictionary<string, Faction> FactionMapping = new Dictionary<string, Faction>(StringComparer.OrdinalIgnoreCase)
    {
        { "Corn", Faction.Solar },
        { "Plains", Faction.Aether },
        { "Swamp", Faction.Overgrowth },
        { "Cotton", Faction.Biolume },
        { "Sand", Faction.Iron },
        { "Universal", Faction.Universal }
    };

    private static readonly Dictionary<string, LandscapeType> LandscapeMapping = new Dictionary<string, LandscapeType>(StringComparer.OrdinalIgnoreCase)
    {
        { "Corn", LandscapeType.Solar },
        { "Plains", LandscapeType.Aether },
        { "Swamp", LandscapeType.Overgrowth },
        { "Cotton", LandscapeType.Biolume },
        { "Sand", LandscapeType.Iron },
        { "None", LandscapeType.None }
    };

    public static Faction ParseFaction(string value, Faction defaultValue = Faction.Universal)
    {
        if (string.IsNullOrEmpty(value)) return defaultValue;

        if (FactionMapping.TryGetValue(value, out Faction mapped))
        {
            return mapped;
        }

        try
        {
            return (Faction)Enum.Parse(typeof(Faction), value, true);
        }
        catch
        {
            return defaultValue;
        }
    }

    public static LandscapeType ParseLandscapeType(string value, LandscapeType defaultValue = LandscapeType.None)
    {
        if (string.IsNullOrEmpty(value)) return defaultValue;

        if (LandscapeMapping.TryGetValue(value, out LandscapeType mapped))
        {
            return mapped;
        }

        try
        {
            return (LandscapeType)Enum.Parse(typeof(LandscapeType), value, true);
        }
        catch
        {
            return defaultValue;
        }
    }
}
