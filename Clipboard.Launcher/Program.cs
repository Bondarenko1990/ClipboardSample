namespace Clipboard.Launcher
{
    internal class Program
    {
        static int Main(string[] args)
        {
            if (Environment.UserInteractive)
            {
                // Run UI
                return Clipboard.Desktop.Program.Main(args);
            }
            else
            {
                // Run Service
                Clipboard.WorkerService.Program.Main(args);
                return 0;
            }
        }
    }
}