using System.Diagnostics;
using System.IO;
using System.Windows;

namespace MonsterEnergyCollectionApp
{
    public partial class App : Application
    {
        private static Process? processAPI;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            string apiPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Server", "MonsterAPI.exe");

            if (File.Exists(apiPath))
            {
                processAPI = Process.Start(new ProcessStartInfo
                {
                    FileName = apiPath,
                    Arguments = $"--urls=\"https://localhost:7240\" --parentPid={Environment.ProcessId}",
                    WorkingDirectory = Path.GetDirectoryName(apiPath),
                    CreateNoWindow = true,
                    UseShellExecute = false
                });
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            base.OnExit(e);
        }
    }
}
