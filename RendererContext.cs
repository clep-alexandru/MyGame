using Silk.NET.SDL;

namespace TheAdventure;

public sealed class RendererContext : IDisposable
{
    private readonly Sdl _sdl;
    private bool _disposed;

    private RendererContext(Sdl sdl, IntPtr window, IntPtr renderer)
    {
        _sdl = sdl;
        Window = window;
        Renderer = renderer;
    }

    public IntPtr Window { get; }

    public IntPtr Renderer { get; }

    public static RendererContext Create(Sdl sdl, string title, int width, int height)
    {
        IntPtr window;
        unsafe
        {
            window = (IntPtr)sdl.CreateWindow(
                title,
                Sdl.WindowposUndefined,
                Sdl.WindowposUndefined,
                width,
                height,
                (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi);
        }

        if (window == IntPtr.Zero)
        {
            var ex = sdl.GetErrorAsException();
            if (ex is not null)
            {
                throw ex;
            }

            throw new InvalidOperationException("Failed to create window.");
        }

        IntPtr renderer;
        unsafe
        {
            renderer = (IntPtr)sdl.CreateRenderer((Window*)window, -1, (uint)RendererFlags.Accelerated);
            sdl.RenderSetVSync((Renderer*)renderer, 1);
        }

        if (renderer == IntPtr.Zero)
        {
            var ex = sdl.GetErrorAsException();
            if (ex is not null)
            {
                throw ex;
            }

            throw new InvalidOperationException("Failed to create renderer.");
        }

        return new RendererContext(sdl, window, renderer);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        unsafe
        {
            if (Renderer != IntPtr.Zero)
            {
                _sdl.DestroyRenderer((Renderer*)Renderer);
            }

            if (Window != IntPtr.Zero)
            {
                _sdl.DestroyWindow((Window*)Window);
            }
        }

        _disposed = true;
    }
}
