using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace AppWPF
{
    public class WebServer
    {
        private WebApplication? app;

        public int Start()
        {
            try
            {
                Console.WriteLine("start web server...");
                ServerAspnet.Program.Main(new string[] { "run_async" });

                app = ServerAspnet.Program.app;
                var port = ServerAspnet.Program.port;
                Console.WriteLine($"port: {port}");
                return port;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error web server: {ex.Message}");
                return 0;
            }
        }

        public void Stop() => app?.StopAsync();
    }
}
