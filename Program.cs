using System;
using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace WMPClone
{
    internal static class Program
    {
        private static readonly string LogPath =
            Path.Combine(AppContext.BaseDirectory, "vikingbypass.log");

        [STAThread]
        public static void Main()
        {
            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
                Log("[AppDomain] " + e.ExceptionObject);
            try
            {
                var app = new App
                {
                    StartupUri = new Uri("LoginWindow.xaml", UriKind.Relative)
                };
                app.DispatcherUnhandledException += (_, e) =>
                {
                    Log("[Dispatcher] " + e.Exception);
                    e.Handled = true;
                };
                Log("[Main] starting");
                app.Run();
                Log("[Main] app.Run returned");
            }
            catch (Exception ex)
            {
                Log("[Main] " + ex);
                throw;
            }
        }

        private static void Log(string msg)
        {
            try { File.AppendAllText(LogPath, DateTime.Now.ToString("o") + " " + msg + Environment.NewLine); }
            catch { }
        }
    }
}
