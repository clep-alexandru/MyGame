using Silk.NET.SDL;

namespace TheAdventure;

public abstract class GameSceneBase : IGameScene
{
    public bool ShouldQuit { get; protected set; }

    public abstract void HandleKeyDown(KeyCode keyCode);

    public abstract void Update(TimeSpan elapsed);

    public abstract unsafe void Render(Sdl sdl, Renderer* renderer);
}
