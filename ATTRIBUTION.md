# Attribution

- Word lists
  - `valid_guesses.csv` — Kaggle wordlist dataset (source: https://www.kaggle.com/datasets/paramamithra/wordle-words/data?select=valid_guesses.csv). License: Open Database License (ODbL) 1.0
  - `valid_solutions.csv` — Kaggle solutions dataset (source: https://www.kaggle.com/datasets/bcruise/wordle-valid-words/data?select=valid_solutions.csv). License: CC0 / Public Domain.

- How the data is used
  - `valid_guesses.csv` is loaded at runtime as the set of allowed guesses (filtered to 5-letter words, uppercased).
  - `valid_solutions.csv` is used as the pool of possible solutions (filtered to 5-letter words, uppercased).
