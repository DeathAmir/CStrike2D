using System;
using System.IO;
using System.Threading.Tasks;

namespace CStrike2D
{
    internal static class Program
    {
        private static readonly string LogPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CStrike2D-crash.log");

        [STAThread]
        private static void Main(string[] args)
        {
            System.Console.Title = "CStrike2D Client";
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
            TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;

            try
            {
                Log("CStrike2D client starting...");
                Log("Base directory: " + AppDomain.CurrentDomain.BaseDirectory);
                Log("Runtime: " + Environment.Version);

                using (CStrike2D game = new CStrike2D())
                {
                    Log("Game instance created. Starting MonoGame window...");
                    game.Run();
                }

                Log("Game closed normally.");
            }
            catch (Exception ex)
            {
                Log("FATAL ERROR:");
                Log(ex.ToString());
                System.Console.Error.WriteLine();
                System.Console.Error.WriteLine("CStrike2D failed to start:");
                System.Console.Error.WriteLine(ex);
                System.Console.Error.WriteLine();
                System.Console.Error.WriteLine("Details saved to: " + LogPath);

                if (!System.Console.IsInputRedirected)
                {
                    System.Console.Error.WriteLine("Press Enter to close...");
                    System.Console.ReadLine();
                }

                Environment.ExitCode = 1;
            }
        }

        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs args)
        {
            Log("UNHANDLED EXCEPTION:");
            Log(args.ExceptionObject == null ? "Unknown exception" : args.ExceptionObject.ToString());
        }

        private static void OnUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs args)
        {
            Log("UNOBSERVED TASK EXCEPTION:");
            Log(args.Exception.ToString());
            args.SetObserved();
        }

        private static void Log(string message)
        {
            string line = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "] " + message;
            try
            {
                File.AppendAllText(LogPath, line + Environment.NewLine);
            }
            catch
            {
            }

            System.Console.WriteLine(line);
        }
    }
}