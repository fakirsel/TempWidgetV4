using System.Threading;
using System.Windows;

namespace TempWidgetV4
{
    public partial class App : Application
    {
        private const string SingleInstanceMutexName = @"Local\TempWidgetV4_SingleInstance";
        private Mutex? singleInstanceMutex;
        private bool ownsMutex;

        protected override void OnStartup(StartupEventArgs e)
        {
            // Aynı anda yalnızca tek bir TempWidgetV4 örneğinin çalışmasını sağlar.
            singleInstanceMutex = new Mutex(initiallyOwned: true, SingleInstanceMutexName, out ownsMutex);
            if (!ownsMutex)
            {
                singleInstanceMutex.Dispose();
                singleInstanceMutex = null;
                Shutdown();
                return;
            }

            base.OnStartup(e);

            var mainWindow = new MainWindow();
            MainWindow = mainWindow;
            mainWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            if (singleInstanceMutex != null)
            {
                if (ownsMutex)
                {
                    try
                    {
                        singleInstanceMutex.ReleaseMutex();
                    }
                    catch
                    {
                        // Çıkışta mutex bırakma hatasını yoksay.
                    }
                }

                singleInstanceMutex.Dispose();
                singleInstanceMutex = null;
            }

            base.OnExit(e);
        }
    }
}
