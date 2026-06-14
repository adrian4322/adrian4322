using TheAdventure.Core;

namespace TheAdventure.Hosting;

// AI-generated-start
// Scaffolding-ul de input (mapare taste -> comenzi) a fost generat in mare parte
// cu AI, apoi revizuit de mine.

internal static class InputMapper
{
    public static Command? Map(KeyCode key) => key switch
    {
        KeyCode.Up    or KeyCode.W => new MoveCommand(Direction.Up),
        KeyCode.Down  or KeyCode.S => new MoveCommand(Direction.Down),
        KeyCode.Left  or KeyCode.A => new MoveCommand(Direction.Left),
        KeyCode.Right or KeyCode.D => new MoveCommand(Direction.Right),
        KeyCode.R                  => new ResetCommand(),
        KeyCode.Return or KeyCode.KpEnter => new ContinueCommand(),
        KeyCode.Escape             => new QuitCommand(),
        _ => null,
    };
}
// AI-generated-end