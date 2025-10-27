using System;
using System.Net.Sockets;
using System.Text;
using Newtonsoft.Json;

namespace Multi_Socket
{
    public class TcpHelper : IDisposable
    {
        private string host;
        private int port;
        private TcpClient client;

        public TcpHelper(string host = "127.0.0.1", int port = 9000)
        {
            this.host = host;
            this.port = port;
        }

        public dynamic SendRequest(object requestObj)
        {
            client = new TcpClient();
            client.Connect(host, port);

            using (NetworkStream ns = client.GetStream())
            {
                string reqJson = JsonConvert.SerializeObject(requestObj);
                byte[] outb = Encoding.UTF8.GetBytes(reqJson);
                ns.Write(outb, 0, outb.Length);

                byte[] buffer = new byte[8192];
                int read = ns.Read(buffer, 0, buffer.Length);
                if (read <= 0) return null;

                string respJson = Encoding.UTF8.GetString(buffer, 0, read);
                return JsonConvert.DeserializeObject(respJson);
            }
        }

        public void Dispose()
        {
            client?.Close();
        }
    }
}
