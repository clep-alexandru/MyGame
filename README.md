# Wordle Clone

A small Wordle-like game implemented in C# using .NET 10 and Silk.NET (SDL). The game picks a 5-letter solution from a solutions list and accepts guesses from a larger list with valid guesses. 
Player stats (wins, losses, streak) are saved to disk.

## Quick start
1. Ensure .NET 10 SDK is installed.
2. From the repository root run:
   ```bash
   dotnet run --project TheAdventure
   ```
## Description of the game
Guess the 5-letter word in 6 attempts. Letters in the correct position are green, letters present elsewhere are yellow, absent letters are gray.

## Controls
- Type **A–Z** to enter letters
- **Backspace** — delete last letter
- **Enter** — submit guess
- **Esc** — quit

## How to play
- You have 6 attempts to guess the solution (5 letters).
- Valid guesses are checked against `valid_guesses.csv`.
- Solutions are chosen only from `valid_solutions.csv`.
- After each guess the tiles update to show correctness => green means correct letter in correct position, yellow means correct letter in wrong position, gray means letter not present in solution.
- There is another list of fallback words, to ensure that the game works even if the solution file cannot be read. 

## Persistence
Player statistics (wins, losses, best/current streak) are persisted to the local app data folder as JSON between runs.

## Word lists & attribution
- `valid_guesses.csv` and `valid_solutions.csv` are external datasets (Kaggle). The solution list provided under CC0; see `ATTRIBUTION.md` for full source and license text.

## AI usage
This project used AI assistance. A full disclosure of all AI-generated content is found in the `AI_USAGE.md` file.

