using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure.Rendering;

// AI-generated-start
// Stratul de plumbing peste Silk.NET/SDL a fost generat in mare parte cu AI,
// apoi inteles si ajustat de mine (vezi AI_USAGE.md).

internal sealed class SdlRenderer : IDisposable
{
    private readonly Sdl _sdl;
    private IntPtr _window;
    private IntPtr _renderer;
    private bool _disposed;

    public int Width { get; }

    public int Height { get; }

    public unsafe SdlRenderer(Sdl sdl, string title, int width, int height)
    {
        ArgumentNullException.ThrowIfNull(sdl);
        ArgumentNullException.ThrowIfNull(title);
        _sdl = sdl;
        Width = width;
        Height = height;

        var window = sdl.CreateWindow(
            title,
            Sdl.WindowposCentered,
            Sdl.WindowposCentered,
            width,
            height,
            (uint)WindowFlags.AllowHighdpi);
        if (window is null)
        {
            throw (Exception?)sdl.GetErrorAsException() ?? new InvalidOperationException("Failed to create window.");
        }
        _window = (IntPtr)window;

        var renderer = sdl.CreateRenderer(window, -1, (uint)RendererFlags.Accelerated);
        if (renderer is null)
        {
            renderer = sdl.CreateRenderer(window, -1, (uint)RendererFlags.Software);
        }
        if (renderer is null)
        {
            sdl.DestroyWindow(window);
            _window = IntPtr.Zero;
            throw (Exception?)sdl.GetErrorAsException() ?? new InvalidOperationException("Failed to create renderer.");
        }
        _renderer = (IntPtr)renderer;

        sdl.RenderSetVSync(renderer, 1);
        sdl.SetRenderDrawBlendMode(renderer, BlendMode.Blend);
    }

    public unsafe void Clear(Color color)
    {
        var r = (Renderer*)_renderer;
        _sdl.SetRenderDrawColor(r, color.R, color.G, color.B, color.A);
        _sdl.RenderClear(r);
    }

    public unsafe void FillRect(int x, int y, int w, int h, Color color)
    {
        var r = (Renderer*)_renderer;
        _sdl.SetRenderDrawColor(r, color.R, color.G, color.B, color.A);
        var rect = new Rectangle<int>(x, y, w, h);
        _sdl.RenderFillRect(r, &rect);
    }

    public unsafe void Present()
    {
        _sdl.RenderPresent((Renderer*)_renderer);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        unsafe
        {
            if (_renderer != IntPtr.Zero)
            {
                _sdl.DestroyRenderer((Renderer*)_renderer);
                _renderer = IntPtr.Zero;
            }
            if (_window != IntPtr.Zero)
            {
                _sdl.DestroyWindow((Window*)_window);
                _window = IntPtr.Zero;
            }
        }
    }
}
// AI-generated-end
