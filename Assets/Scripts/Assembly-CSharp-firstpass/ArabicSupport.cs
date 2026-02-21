using System;
using System.Collections.Generic;
using System.Text;

public class ArabicSupport
{
    public static string Fix(string input)
    {
        return ArabicFixer.Fix(input);
    }
}

public static class ArabicFixer
{
    private static List<ArabicMapping> mapping = new List<ArabicMapping>();

    static ArabicFixer()
    {
        // ... (existing mappings)
        mapping.Add(new ArabicMapping(0x0627, 0xFE8D, 0xFE8D, 0xFE8E, 0xFE8E)); // Alef
        mapping.Add(new ArabicMapping(0x0628, 0xFE8F, 0xFE91, 0xFE92, 0xFE90)); // Beh
        mapping.Add(new ArabicMapping(0x062A, 0xFE95, 0xFE97, 0xFE98, 0xFE96)); // Teh
        mapping.Add(new ArabicMapping(0x062B, 0xFE99, 0xFE9B, 0xFE9C, 0xFE9A)); // Theh
        mapping.Add(new ArabicMapping(0x062C, 0xFE9D, 0xFE9F, 0xFEA0, 0xFE9E)); // Jeem
        mapping.Add(new ArabicMapping(0x062D, 0xFEA1, 0xFEA3, 0xFEA4, 0xFEA2)); // Hah
        mapping.Add(new ArabicMapping(0x062E, 0xFEA5, 0xFEA7, 0xFEA8, 0xFEA6)); // Khah
        mapping.Add(new ArabicMapping(0x062F, 0xFEA9, 0xFEA9, 0xFEAA, 0xFEAA)); // Dal
        mapping.Add(new ArabicMapping(0x0630, 0xFEAB, 0xFEAB, 0xFEAC, 0xFEAC)); // Thal
        mapping.Add(new ArabicMapping(0x0631, 0xFEAD, 0xFEAD, 0xFEAE, 0xFEAE)); // Reh
        mapping.Add(new ArabicMapping(0x0632, 0xFEAF, 0xFEAF, 0xFEB0, 0xFEB0)); // Zain
        mapping.Add(new ArabicMapping(0x0633, 0xFEB1, 0xFEB3, 0xFEB4, 0xFEB2)); // Seen
        mapping.Add(new ArabicMapping(0x0634, 0xFEB5, 0xFEB7, 0xFEB8, 0xFEB6)); // Sheen
        mapping.Add(new ArabicMapping(0x0635, 0xFEB9, 0xFEBB, 0xFEBC, 0xFEBA)); // Sad
        mapping.Add(new ArabicMapping(0x0636, 0xFEBD, 0xFEBF, 0xFEC0, 0xFEBE)); // Dad
        mapping.Add(new ArabicMapping(0x0637, 0xFEC1, 0xFEC3, 0xFEC4, 0xFEC2)); // Tah
        mapping.Add(new ArabicMapping(0x0638, 0xFEC5, 0xFEC7, 0xFEC8, 0xFEC6)); // Zah
        mapping.Add(new ArabicMapping(0x0639, 0xFEC9, 0xFECB, 0xFECC, 0xFECA)); // Ain
        mapping.Add(new ArabicMapping(0x063A, 0xFECD, 0xFECF, 0xFED0, 0xFECE)); // Ghain
        mapping.Add(new ArabicMapping(0x0641, 0xFED1, 0xFED3, 0xFED4, 0xFED2)); // Feh
        mapping.Add(new ArabicMapping(0x0642, 0xFED5, 0xFED7, 0xFED8, 0xFED6)); // Qaf
        mapping.Add(new ArabicMapping(0x0643, 0xFED9, 0xFEDB, 0xFEDC, 0xFEDA)); // Kaf
        mapping.Add(new ArabicMapping(0x0644, 0xFEDD, 0xFEDF, 0xFEE0, 0xFEDE)); // Lam
        mapping.Add(new ArabicMapping(0x0645, 0xFEE1, 0xFEE3, 0xFEE4, 0xFEE2)); // Meem
        mapping.Add(new ArabicMapping(0x0646, 0xFEE5, 0xFEE7, 0xFEE8, 0xFEE6)); // Noon
        mapping.Add(new ArabicMapping(0x0647, 0xFEE9, 0xFEEB, 0xFEEC, 0xFEEA)); // Heh
        mapping.Add(new ArabicMapping(0x0648, 0xFEED, 0xFEED, 0xFEEE, 0xFEEE)); // Waw
        mapping.Add(new ArabicMapping(0x064A, 0xFEF1, 0xFEF3, 0xFEF4, 0xFEF2)); // Yeh
        mapping.Add(new ArabicMapping(0x0649, 0xFEEF, 0xFEEF, 0xFEF0, 0xFEF0)); // Alef Maksura
        mapping.Add(new ArabicMapping(0x0629, 0xFE93, 0xFE93, 0xFE94, 0xFE94)); // Teh Marbuta
        mapping.Add(new ArabicMapping(0x0622, 0xFE81, 0xFE81, 0xFE82, 0xFE82)); // Alef Madda
        mapping.Add(new ArabicMapping(0x0623, 0xFE83, 0xFE83, 0xFE84, 0xFE84)); // Alef Hamza Above
        mapping.Add(new ArabicMapping(0x0625, 0xFE87, 0xFE87, 0xFE88, 0xFE88)); // Alef Hamza Below
        mapping.Add(new ArabicMapping(0x0624, 0xFE85, 0xFE85, 0xFE86, 0xFE86)); // Waw Hamza
        mapping.Add(new ArabicMapping(0x0626, 0xFE89, 0xFE8B, 0xFE8C, 0xFE8A)); // Yeh Hamza
        mapping.Add(new ArabicMapping(0x0621, 0xFE80, 0xFE80, 0xFE80, 0xFE80)); // Hamza
    }

    private static bool IsRightJoining(ArabicMapping m)
    {
        return m.Final != m.Isolated;
    }

    private static bool IsLeftJoining(ArabicMapping m)
    {
        return m.Initial != m.Isolated;
    }

    public static string Fix(string str)
    {
        if (string.IsNullOrEmpty(str)) return str;

        char[] chars = str.ToCharArray();
        char[] result = new char[chars.Length];

        for (int i = 0; i < chars.Length; i++)
        {
            // Handle Lam-Alef combinations
            if (chars[i] == '\u0644' && i < chars.Length - 1)
            {
                char nextChan = chars[i + 1];
                int lamAlefChar = 0;
                switch (nextChan)
                {
                    case '\u0622': lamAlefChar = 0xFEF5; break; // Madda
                    case '\u0623': lamAlefChar = 0xFEF7; break; // Hamza Above
                    case '\u0625': lamAlefChar = 0xFEF9; break; // Hamza Below
                    case '\u0627': lamAlefChar = 0xFEFB; break; // Alef
                }

                if (lamAlefChar != 0)
                {
                    bool laPrevConnects = false;
                    if (i > 0)
                    {
                        ArabicMapping prevM = GetMapping(chars[i - 1]);
                        if (prevM != null && IsLeftJoining(prevM)) laPrevConnects = true;
                    }

                    if (laPrevConnects) result[i] = (char)(lamAlefChar + 1); // Final form is one after isolated
                    else result[i] = (char)lamAlefChar;

                    result[i + 1] = '\0'; // Mark for skipping
                    i++;
                    continue;
                }
            }

            ArabicMapping m = GetMapping(chars[i]);
            if (m == null)
            {
                result[i] = chars[i];
                continue;
            }

            bool prevConnects = false;
            if (i > 0)
            {
                // Check if previous character was a Lam-Alef or connects left
                if (result[i-1] == '\0' && i > 1) { /* Lam-Alef handled above, it never connects left */ }
                else
                {
                    ArabicMapping prevM = GetMapping(chars[i - 1]);
                    if (prevM != null && IsLeftJoining(prevM)) prevConnects = true;
                }
            }

            bool nextConnects = false;
            if (i < chars.Length - 1)
            {
                ArabicMapping nextM = GetMapping(chars[i + 1]);
                if (nextM != null && IsRightJoining(nextM)) nextConnects = true;
                // Special case for next Lam-Alef (starts with Lam, which joins right)
                if (chars[i+1] == '\u0644' && i < chars.Length - 2)
                {
                    char nextNext = chars[i+2];
                    if (nextNext == '\u0622' || nextNext == '\u0623' || nextNext == '\u0625' || nextNext == '\u0627')
                        nextConnects = true;
                }
            }

            if (prevConnects && nextConnects) result[i] = (char)m.Medial;
            else if (prevConnects) result[i] = (char)m.Final;
            else if (nextConnects) result[i] = (char)m.Initial;
            else result[i] = (char)m.Isolated;
        }

        // Filter out markers and reverse each line for RTL
        StringBuilder finalOutput = new StringBuilder();
        StringBuilder lineBuilder = new StringBuilder();
        
        for (int i = 0; i < result.Length; i++)
        {
            if (result[i] == '\0') continue;
            if (result[i] == '\n')
            {
                finalOutput.Append(ReverseLine(lineBuilder.ToString()));
                finalOutput.Append('\n');
                lineBuilder.Length = 0;
            }
            else
            {
                lineBuilder.Append(result[i]);
            }
        }
        finalOutput.Append(ReverseLine(lineBuilder.ToString()));

        return finalOutput.ToString();
    }

    private static string ReverseLine(string line)
    {
        if (string.IsNullOrEmpty(line)) return line;
        char[] chars = line.ToCharArray();
        Array.Reverse(chars);
        return new string(chars);
    }

    private static ArabicMapping GetMapping(char c)
    {
        foreach (var m in mapping)
        {
            if (m.Source == (int)c) return m;
        }
        return null;
    }
}

public class ArabicMapping
{
    public int Source;
    public int Isolated;
    public int Initial;
    public int Medial;
    public int Final;

    public ArabicMapping(int source, int isolated, int initial, int medial, int final)
    {
        Source = source;
        Isolated = isolated;
        Initial = initial;
        Medial = medial;
        Final = final;
    }
}
