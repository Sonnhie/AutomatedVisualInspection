using AutomatedVisualInspection.Core.Interfaces;
using AutomatedVisualInspection.Vision.Cameras;
using AutomatedVisualInspection.WinForms.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace AutomatedVisualInspection.WinForms
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.



            ApplicationConfiguration.Initialize();

            var service = new ServiceCollection();
            service.AddSingleton<ICameraService, CameraService>();
            service.AddTransient<RootForm>();
            using var provider = service.BuildServiceProvider();

            Application.Run(provider.GetRequiredService<RootForm>());
        }
    }
}
