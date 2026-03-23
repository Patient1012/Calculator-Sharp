using Silk.NET.Windowing;
using Silk.NET.Input;
using Silk.NET.OpenGL;
using Silk.NET.Maths;

namespace Calculator;

public class Program
{
    private static IWindow? _window;

    public static void Main(string[] args)
    {

        WindowOptions options = WindowOptions.Default with
        {
            Size = new Vector2D<int>(800, 600),
            Title = "Calculator#"
        };

        _window = Window.Create(options);
        _window.Load += OnLoad;
        _window.Update += OnUpdate;
        _window.Render += OnRender;


        _window.Run();
    }

    private static void OnLoad()
    {

    }

    private static void OnUpdate(double deltaTime)
    {

    }

    private static void OnRender(double deltaTime)
    {

    }

}
