using System.Linq;
using Silk.NET.SDL;

namespace TheAdventure;

//basically the grid of the game is a matrix, _letters, and every row is counted as a guess, and every column is a letter in the guess. there is another matrix, _states, that tracks the state of the letters.
public enum TileState
{
    Empty,
    Correct,
    Present,
    Absent
}

public sealed class WordleGame : GameSceneBase
{
    public const int WordLength = 5;
    public const int MaxAttempts = 6;

    private readonly Grid<char?> _letters;
    private readonly Grid<TileState> _states;
    private readonly WordList _wordList;
    private readonly SaveDataStore _saveDataStore;
    private readonly Random _random = new();
    private WordleStats _stats;
    private string _answer;
    private int _currentRow;
    private int _currentCol;
    private bool _gameOver;
    private bool _won;
    private string? _message;
    private TimeSpan _messageTimeLeft;

    public WordleGame(WordList wordList, SaveDataStore saveDataStore, WordleStats stats)
    {
        _wordList = wordList;
        _saveDataStore = saveDataStore;
        _stats = stats;
        _letters = new Grid<char?>(MaxAttempts, WordLength);
        _states = new Grid<TileState>(MaxAttempts, WordLength, TileState.Empty);
        _answer = _wordList.GetRandomWord(_random);
    }

    public override void HandleKeyDown(KeyCode keyCode)
    {
        if (keyCode == KeyCode.Escape)
        {
            ShouldQuit = true;
            return;
        }

        if (_gameOver)
        {
            if (keyCode == KeyCode.Return)
            {
                StartNewGame();
            }

            return;
        }

        switch (keyCode)
        {
            case KeyCode.Backspace:
                RemoveLetter();
                break;
            case KeyCode.Return:
                SubmitGuess();
                break;
            case >= KeyCode.A and <= KeyCode.Z:
                var letter = (char)('A' + ((int)keyCode - (int)KeyCode.A));
                AppendLetter(letter);
                break;
        }
    }

    public override void Update(TimeSpan elapsed)
    {
        if (_messageTimeLeft <= TimeSpan.Zero)
        {
            return;
        }

        _messageTimeLeft -= elapsed;
        if (_messageTimeLeft <= TimeSpan.Zero)
        {
            _message = null;
        }
    }

    public override unsafe void Render(Sdl sdl, Renderer* renderer)
    {
        //AI-generated-start
        int width;
        int height;
        sdl.GetRendererOutputSize(renderer, &width, &height);
        var cellSize = Math.Min(width / 7, height / 9);
        var cellGap = Math.Max(6, cellSize / 10);
        var gridWidth = (WordLength * cellSize) + ((WordLength - 1) * cellGap);
        var gridHeight = (MaxAttempts * cellSize) + ((MaxAttempts - 1) * cellGap);
        var startX = (width - gridWidth) / 2;
        var startY = (height - gridHeight) / 2 + 20;

        for (var row = 0; row < MaxAttempts; row++)
        {
            for (var col = 0; col < WordLength; col++)
            {
                var tileX = startX + (col * (cellSize + cellGap));
                var tileY = startY + (row * (cellSize + cellGap));
                var color = GetTileColor(_states[row, col]);

                sdl.SetRenderDrawColor(renderer, color.R, color.G, color.B, 255);
                DrawFilledRect(sdl, renderer, tileX, tileY, cellSize, cellSize);

                sdl.SetRenderDrawColor(renderer, 40, 40, 40, 255);
                DrawRectOutline(sdl, renderer, tileX, tileY, cellSize, cellSize);

                var letter = _letters[row, col];
                if (letter is not null)
                {
                    var scale = Math.Max(2, cellSize / 16);
                    var textWidth = 5 * scale;
                    var textHeight = 7 * scale;
                    var textX = tileX + (cellSize - textWidth) / 2;
                    var textY = tileY + (cellSize - textHeight) / 2;
                    PixelFont.DrawText(sdl, renderer, letter.Value.ToString(), textX, textY, scale, new RgbColor(30, 30, 30));
                }
            }
        }
        //AI-generated-end
        PixelFont.DrawText(sdl, renderer, "WORDLE CLONE", startX, startY - 50, 3, new RgbColor(30, 30, 30));
        PixelFont.DrawText(sdl, renderer, $"WINS:{_stats.Wins} LOSS:{_stats.Losses} STREAK:{_stats.CurrentStreak}",
            startX, startY + gridHeight + 20, 2, new RgbColor(30, 30, 30));

        if (_message is not null)
        {
            PixelFont.DrawText(sdl, renderer, _message, startX, startY + gridHeight + 45, 2, new RgbColor(200, 40, 40));
        }

        if (_gameOver)
        {
            var endMessage = _won ? "YOU WIN" : $"YOU LOSE ({_answer})";
            PixelFont.DrawText(sdl, renderer, endMessage, startX, startY - 20, 2, new RgbColor(30, 30, 30));
            PixelFont.DrawText(sdl, renderer, "PRESS ENTER", startX, startY + gridHeight + 70, 2, new RgbColor(30, 30, 30));
        }
    }

    private void AppendLetter(char letter)
    {
        if (_currentCol >= WordLength)
        {
            return;
        }

        _letters[_currentRow, _currentCol] = letter;
        _currentCol++;
    }

    private void RemoveLetter()
    {
        if (_currentCol <= 0)
        {
            return;
        }

        _currentCol--;
        _letters[_currentRow, _currentCol] = null;
    }

    private void SubmitGuess()
    {
        if (_currentCol < WordLength)
        {
            ShowMessage("NOT ENOUGH");
            return;
        }

        var guessChars = _letters.GetRow(_currentRow).Select(c => c ?? ' ').ToArray();
        var guess = new string(guessChars);

        if (!_wordList.AllWords.Contains(guess))
        {
            ShowMessage("NOT IN LIST");
            return;
        }

        var results = EvaluateGuess(guess);
        for (var col = 0; col < WordLength; col++)
        {
            _states[_currentRow, col] = results[col];
        }

        if (guess == _answer)
        {
            _gameOver = true;
            _won = true;
            _stats = _stats.WithWin();
            _saveDataStore.SaveAsync(_stats).GetAwaiter().GetResult();
            return;
        }

        if (_currentRow >= MaxAttempts - 1)
        {
            _gameOver = true;
            _won = false;
            _stats = _stats.WithLoss();
            _saveDataStore.SaveAsync(_stats).GetAwaiter().GetResult();
            return;
        }

        _currentRow++;
        _currentCol = 0;
    }

    private TileState[] EvaluateGuess(string guess)
    {
        var guessChars = guess.ToCharArray();
        var answerChars = _answer.ToCharArray();
        var results = new TileState[WordLength];

        for (var i = 0; i < WordLength; i++)
        {
            if (guessChars[i] == answerChars[i])
            {
                results[i] = TileState.Correct;
            }
        }

        var remainingCounts = answerChars
            .Where((c, index) => guessChars[index] != c)
            .GroupBy(c => c)
            .ToDictionary(group => group.Key, group => group.Count());

        for (var i = 0; i < WordLength; i++)
        {
            if (results[i] == TileState.Correct)
            {
                continue;
            }

            if (remainingCounts.TryGetValue(guessChars[i], out var count) && count > 0)
            {
                results[i] = TileState.Present;
                remainingCounts[guessChars[i]] = count - 1;
            }
            else
            {
                results[i] = TileState.Absent;
            }
        }

        return results;
    }

    private void StartNewGame()
    {
        _letters.Clear();
        _states.Clear(TileState.Empty);
        _currentRow = 0;
        _currentCol = 0;
        _gameOver = false;
        _won = false;
        _message = null;
        _answer = _wordList.GetRandomWord(_random);
    }

    private void ShowMessage(string message)
    {
        _message = message;
        _messageTimeLeft = TimeSpan.FromSeconds(2);
    }

    private static RgbColor GetTileColor(TileState state)
    {
        return state switch
        {
            TileState.Correct => new RgbColor(106, 170, 100),
            TileState.Present => new RgbColor(201, 180, 88),
            TileState.Absent => new RgbColor(120, 124, 126),
            _ => new RgbColor(211, 214, 218)
        };
    }

    
    private static unsafe void DrawFilledRect(Sdl sdl, Renderer* renderer, int x, int y, int width, int height)
    {
        for (var row = 0; row < height; row++)
        {
            sdl.RenderDrawLine(renderer, x, y + row, x + width - 1, y + row);
        }
    }

    private static unsafe void DrawRectOutline(Sdl sdl, Renderer* renderer, int x, int y, int width, int height)
    {
        var maxX = x + width - 1;
        var maxY = y + height - 1;
        sdl.RenderDrawLine(renderer, x, y, maxX, y);
        sdl.RenderDrawLine(renderer, x, maxY, maxX, maxY);
        sdl.RenderDrawLine(renderer, x, y, x, maxY);
        sdl.RenderDrawLine(renderer, maxX, y, maxX, maxY);
    }
}
