namespace TheAdventure;

public sealed class InvalidWordLengthException : Exception
{
    public InvalidWordLengthException(string word, int expectedLength)
        : base($"Word '{word}' does not match expected length {expectedLength}.")
    {
    }
}
