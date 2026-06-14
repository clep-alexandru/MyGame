using System.Diagnostics;
using Silk.NET.SDL;

namespace TheAdventure;

public static class Program
{
    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());

        var sdlInitResult = sdl.Init(Sdl.InitVideo | Sdl.InitAudio | Sdl.InitEvents | Sdl.InitTimer | Sdl.InitGamecontroller |
                                     Sdl.InitJoystick);
        if (sdlInitResult < 0)
        {
            throw new InvalidOperationException("Failed to initialize SDL.");
        }

        using var context = RendererContext.Create(sdl, "Wordle Clone", 800, 800);
        var timer = Stopwatch.StartNew();
        var saveDataStore = new SaveDataStore();
        var stats = saveDataStore.LoadAsync().GetAwaiter().GetResult();
        var game = new WordleGame(new WordList(), saveDataStore, stats);

        var ev = new Event();
        var quit = false;

        while (!quit)
        {
            while (sdl.PollEvent(ref ev) != 0)
            {
                if (ev.Type == (uint)EventType.Quit)
                {
                    quit = true;
                    break;
                }

                if (ev.Type == (uint)EventType.Keydown)
                {
                    game.HandleKeyDown((KeyCode)ev.Key.Keysym.Scancode);
                }
            }

            if (game.ShouldQuit)
            {
                quit = true;
            }

            var elapsed = timer.Elapsed;
            timer.Restart();
            game.Update(elapsed);

            unsafe
            {
                var r = (Renderer*)context.Renderer;
                sdl.SetRenderDrawColor(r, 245, 245, 245, 255);
                sdl.RenderClear(r);
                game.Render(sdl, r);
                sdl.RenderPresent(r);
            }
        }

        sdl.Quit();
    }
}
