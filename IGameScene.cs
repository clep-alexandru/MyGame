using Silk.NET.SDL;

namespace TheAdventure;

public interface IGameScene
{
    bool ShouldQuit { get; }

    void HandleKeyDown(KeyCode keyCode);

    void Update(TimeSpan elapsed);

    unsafe void Render(Sdl sdl, Renderer* renderer);
}
