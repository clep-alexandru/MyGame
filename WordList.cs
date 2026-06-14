using System.Linq;

namespace TheAdventure;

public sealed class WordList
{
    //AI-generated-start
    private static readonly string[] FallbackWords =
    [
        "APPLE", "BRAVE", "CRANE", "DELTA", "EAGER", "FAITH", "GHOST", "HONEY", "IVORY", "JUMBO",
        "KNIFE", "LEMON", "MANGO", "NINJA", "OCEAN", "PIANO", "QUICK", "ROBIN", "SUNNY", "TIGER",
        "ULTRA", "VIVID", "WALTZ", "XENON", "YOUTH", "ZEBRA", "BLINK", "CHASE", "DWARF", "FROST",
        "BLADE", "CANDY", "DREAM", "ELDER", "FLAME", "GLASS", "HARBOR", "INFER", "JELLY", "KOALA",
        "LUNAR", "MAPLE", "NORTH", "OPERA", "PLANT", "QUEST", "RIVER", "STONE", "TRAIL", "UNITY",
        "VIRUS", "WINDY", "YACHT", "ZESTY", "ALERT", "BERRY", "CHIME", "DAISY", "EPOCH", "FJORD",
        "GRACE", "HUMAN", "INDEX", "JUDGE", "KARMA", "LASER", "METAL", "NOVEL", "OLIVE", "PRISM",
        "QUILT", "RANCH", "SOLAR", "TRUST", "URBAN", "VISTA", "WORTH", "YIELD", "ZONAL", "ANGEL",
        "BEACH", "CLOUD", "DRIFT", "EMBER", "FRAME", "GIANT", "HEART", "IDEAL", "JOKER", "KNACK",
        "LIGHT", "MIGHT", "NERVE", "OASIS", "PEARL", "RHYME", "SHELF", "THORN", "USAGE", "VALUE",
        "WATER", "YOUNG", "ZIPPY", "ACORN", "BRICK", "CHAIN", "DODGE", "ELECT", "FROZE", "GRIND",
        "HUMID", "ILIAC", "JAZZY", "KNEEL", "LEAFY", "MERCY", "NOBLE", "OCTAL", "PUNCH", "ROYAL",
        "SHINE", "TALLY", "UNION", "VIGOR", "WOVEN", "YOKED", "ZEBRA", "ALBUM", "BISON", "CHARM",
        "DIVER", "ELBOW", "FABLE", "GLOBE", "HOTEL", "ICING", "JELLO", "KITES", "LEMUR", "MOVER",
        "NINTH", "OVERT", "PRIDE", "RHYTH", "SMILE", "TRIBE", "USUAL", "VALVE", "WIDEN", "YIELD",
        "ZORRO", "AMBER", "BAGEL", "CARGO", "DANCE", "EARTH", "FIBER", "GLOAM", "HASTE", "IGLOO",
        "JUICE", "KNOCK", "LAYER", "MERRY", "NACHO", "OLIVE", "PLUME", "QUARK", "RIDER", "SPORE",
        "TIMED", "UNLIT", "VOWEL", "WRIST", "YOLKS", "ZONED", "ARISE", "BLOOM", "CROWN", "DEBIT",
        "ECLAT", "FLOOD", "GRAPE", "HOVER", "INLET", "JAUNT", "KNEAD", "LOFTY", "MIRTH", "NAIVE",
        "ODDLY", "PILOT", "QUOTA", "RELIC", "SCALE", "TOWER", "USAGE", "VOTER", "WALTZ", "YACHT",
        "ZONAL", "ARENA", "BREEZ", "CRISP", "DRINK", "EAGER", "FAVOR", "GROOM", "HONEY", "ICING",
        "JOLLY", "KNIFE", "LEMON", "MANGO", "NINJA", "OCEAN", "PIANO", "QUICK", "ROBIN", "SUNNY",
        "TIGER", "ULTRA", "VIVID", "WORTH", "XENON", "YOUTH", "ZESTY", "ABBEY", "BASIL", "CLOVE",
        "DUSKY", "EAGLE", "FANCY", "GAUNT", "HIPPO", "ICIER", "JUMPS", "KNEES", "LUCKY", "MOTTO",
        "NIFTY", "ODDER", "PRONE", "QUIET", "RUSTY", "SPLIT", "TEPID", "UNIFY", "VIVID", "WORRY",
        "YUMMY", "ZIPPY", "ADORE", "BIRTH", "CIVIC", "DRAKE", "EVADE", "FLAIR", "GAMMA", "HEDGE",
        "INBOX", "JUDGE", "KAYAK", "LEVEL", "MADAM", "NURSE", "OTTER", "PLAZA", "QUILL", "RADAR",
        "SASSY", "TENET", "ULCER", "VIVID", "WAXEN", "YODEL", "ZEBRA", "AHEAD", "BRISK", "CABLE",
        "DAILY", "ELATE", "FLUTE", "GRACE", "HOTEL", "INFER", "JELLY", "KIOSK", "LASER", "MINER",
        "NORTH", "OPERA", "PLANT", "QUICK", "RIVER", "STONE", "TRAIL", "UNITY", "VIRUS", "WINDY",
        "YACHT", "ZESTY", "ADEPT", "BRINE", "CRATE", "DUMMY", "EPOCH", "FABLE", "GRACE", "HARDY",
        "INNER", "JOKER", "KRAUT", "LUNAR", "METAL", "NOBLE", "OASIS", "PRISM", "QUIRK", "ROUTE",
        "SOLAR", "TRUST", "URBAN", "VISTA", "WORTH", "XENON", "YOUNG", "ZONED", "ANGRY", "BRAWL",
        "CRANK", "DODGE", "ELDER", "FRESH", "GLOOM", "HASTE", "IMPLY", "JELLO", "KNEED", "LAPSE",
        "MERCY", "NINTH", "OCTAL", "PLUME", "QUAIL", "REACH", "SHORE", "TREND", "USUAL", "VOTER",
        "WOVEN", "YIELD", "ZORRO"
    ];
    //AI-generated-end
    private readonly string[] _validGuesses;
    private readonly string[] _solutions;

    public WordList(int wordLength = WordleGame.WordLength)
    {
        WordLength = wordLength;
        _validGuesses = LoadWords("valid_guesses.csv", wordLength);
        _solutions = LoadWords("valid_solutions.csv", wordLength);
    }

    public int WordLength { get; }

    public IReadOnlyList<string> AllWords => _validGuesses;

    public IReadOnlyList<string> Solutions => _solutions;

    public string GetRandomWord(Random random)
    {
        return _solutions[random.Next(_solutions.Length)];
    }

    private static string[] LoadWords(string fileName, int wordLength)
    {
        var path = Path.Combine(AppContext.BaseDirectory, fileName);
        if (File.Exists(path))
        {
            var words = File.ReadLines(path)
                .Skip(1)
                .Select(line => line.Split(',', 2)[0].Trim())
                .Where(word => word.Length == wordLength)
                .Select(word => word.ToUpperInvariant())
                .Distinct(StringComparer.Ordinal)
                .ToArray();

            if (words.Length > 0)
            {
                return words;
            }
        }

        if (FallbackWords.Any(word => word.Length != wordLength))
        {
            var invalid = FallbackWords.First(word => word.Length != wordLength);
            throw new InvalidWordLengthException(invalid, wordLength);
        }

        return FallbackWords;
    }
}
