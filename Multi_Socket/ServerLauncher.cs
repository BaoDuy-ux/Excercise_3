using System;
using System.Threading;
using System.Windows.Forms;

namespace Multi_Socket
{
    public static class ServerLauncher
    {
        private static ServerForm serverForm;
        private static Thread serverThread;

        public static void LaunchServerInWindow()
        {
            if (serverForm == null || serverForm.IsDisposed)
            {
                serverThread = new Thread(() =>
                {
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    serverForm = new ServerForm();
                    Application.Run(serverForm);
                });
                serverThread.IsBackground = true;
                serverThread.SetApartmentState(ApartmentState.STA);
                serverThread.Start();
            }
            else
            {
                serverForm.Activate();
                serverForm.WindowState = FormWindowState.Normal;
            }
        }
    }
}

