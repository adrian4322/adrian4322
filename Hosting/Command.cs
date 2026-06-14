using TheAdventure.Core;

namespace TheAdventure.Hosting;

// Scaffolding-ul de comenzi a fost generat in mare parte cu AI, apoi revizuit de mine.

internal abstract record Command;

internal sealed record MoveCommand(Direction Direction) : Command;

internal sealed record ResetCommand : Command;

internal sealed record ContinueCommand : Command;

internal sealed record QuitCommand : Command;
