# 2048 — The Adventure

A small playable implementation of [2048].

You slide tiles on a 4×4 grid using the arrow keys (or WASD). Adjacent tiles of equal
value merge into a tile with double the value. After every successful move a new tile
(value 2 with 90% probability, 4 with 10%) appears in a random empty cell.
You **win** when any tile reaches 2048 — and may continue past that.
You **lose** when the board fills up with no possible merges left.

## Build and run (Windows)

Requires the **.NET 10 SDK**.

```powershell
dotnet run --project .\TheAdventure.csproj
```

The game opens an 800×800 window.

[text](C:\Users\AdrianBurlacu\Documents\proiecte\Proiect_c#\Poza_2048.png)

## Controls

| Key | Action |
| --- | --- |
| `↑` / `W` | Slide tiles up |
| `↓` / `S` | Slide tiles down |
| `←` / `A` | Slide tiles left |
| `→` / `D` | Slide tiles right |
| `R` | Start a new game (best score is kept) |
| `Enter` | Dismiss the *YOU WIN!* banner and keep playing |
| `Esc` | Quit |

## Persistence

The best score is saved to a small `highscore.txt` file next to the executable and
re-loaded on startup, so your best result is kept between runs. If the file is missing
or unreadable the game just starts the best score at 0.


## AI usage

See [AI_USAGE.md](AI_USAGE.md) for the full disclosure. The code generation was reviewed and fully understood.
