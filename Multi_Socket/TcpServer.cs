using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Newtonsoft.Json;

namespace Multi_Socket
{
    public class TcpServer
    {
        private TcpListener listener;
        private bool isRunning;
        private int connectedClients = 0;

        public event Action<string> LogMessage;
        public event Action<int> ClientCountChanged;

        public void Start(int port = 9000)
        {
            listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
            isRunning = true;

            LogMessage?.Invoke($"Server started on port {port}");

            // Initialize database
            DatabaseHelper.CreateDatabaseIfNotExists();
            DatabaseHelper.CreateTablesIfNotExists();

            // Start accepting clients in a separate thread
            Thread acceptThread = new Thread(AcceptClients);
            acceptThread.IsBackground = true;
            acceptThread.Start();
        }

        private void AcceptClients()
        {
            while (isRunning)
            {
                try
                {
                    TcpClient client = listener.AcceptTcpClient();
                    connectedClients++;
                    ClientCountChanged?.Invoke(connectedClients);

                    // Create a new thread for each client
                    Thread clientThread = new Thread(() => HandleClient(client));
                    clientThread.IsBackground = true;
                    clientThread.Start();
                }
                catch (Exception ex)
                {
                    LogMessage?.Invoke($"Error accepting client: {ex.Message}");
                }
            }
        }

        private void HandleClient(TcpClient client)
        {
            string clientEndPoint = client.Client.RemoteEndPoint?.ToString() ?? "Unknown";
            LogMessage?.Invoke($"Client connected: {clientEndPoint}");

            try
            {
                using (NetworkStream stream = client.GetStream())
                {
                    byte[] buffer = new byte[8192];
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);

                    if (bytesRead > 0)
                    {
                        string requestJson = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        LogMessage?.Invoke($"Received: {requestJson}");

                        dynamic request = JsonConvert.DeserializeObject(requestJson);
                        dynamic response = ProcessRequest(request);

                        string responseJson = JsonConvert.SerializeObject(response);
                        byte[] responseBytes = Encoding.UTF8.GetBytes(responseJson);
                        stream.Write(responseBytes, 0, responseBytes.Length);

                        LogMessage?.Invoke($"Sent: {responseJson}");
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessage?.Invoke($"Error handling client {clientEndPoint}: {ex.Message}");
            }
            finally
            {
                client.Close();
                connectedClients--;
                ClientCountChanged?.Invoke(connectedClients);
                LogMessage?.Invoke($"Client disconnected: {clientEndPoint}");
            }
        }

        private dynamic ProcessRequest(dynamic request)
        {
            try
            {
                string action = request?.action?.ToString();

                if (action == "signup")
                {
                    return HandleSignup(request.payload);
                }
                else if (action == "login")
                {
                    return HandleLogin(request.payload);
                }
                else
                {
                    return new { status = "error", message = "Unknown action" };
                }
            }
            catch (Exception ex)
            {
                return new { status = "error", message = ex.Message };
            }
        }

        private dynamic HandleSignup(dynamic payload)
        {
            string username = payload?.username?.ToString();
            string password = payload?.password?.ToString();
            string email = payload?.email?.ToString();
            string fullname = payload?.fullname?.ToString();
            DateTime? birthday = null;

            if (payload?.birthday != null)
            {
                birthday = payload.birthday.ToObject<DateTime?>();
            }

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(email))
            {
                return new { status = "error", message = "Missing required fields" };
            }

            if (DatabaseHelper.CheckUsernameExists(username))
            {
                return new { status = "error", message = "Username already exists" };
            }

            if (DatabaseHelper.RegisterUser(username, password, email, fullname, birthday))
            {
                return new { status = "ok", message = "Registration successful" };
            }
            else
            {
                return new { status = "error", message = "Failed to register user" };
            }
        }

        private dynamic HandleLogin(dynamic payload)
        {
            string username = payload?.username?.ToString();
            string password = payload?.password?.ToString();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return new { status = "error", message = "Missing username or password" };
            }

            dynamic user = DatabaseHelper.LoginUser(username, password);

            if (user != null)
            {
                return new { status = "ok", message = "Login successful", data = user };
            }
            else
            {
                return new { status = "error", message = "Invalid username or password" };
            }
        }

        public void Stop()
        {
            isRunning = false;
            listener?.Stop();
            LogMessage?.Invoke("Server stopped");
        }
    }
}

