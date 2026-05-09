using System.Net;
using System.Net.Sockets;
using System.Text;

public class program
{
    static void Main(String[] args)
    {

        List<EndPoint> clients = new List<EndPoint>();
        Random rng = new Random();
        int rnn = rng.Next(0, 101);
        EndPoint IPEP = new IPEndPoint(IPAddress.Any, 9000);
        using Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        socket.Bind(IPEP);
        while (true)
        {
            byte[] buffer = new byte[1024];
            EndPoint remoteIPEP = new IPEndPoint(IPAddress.Any, 0);

            int read = socket.ReceiveFrom(buffer, ref remoteIPEP);
            string message = Encoding.UTF8.GetString(buffer, 0, read);
            Console.WriteLine(message + " " + remoteIPEP.ToString());
            if (!clients.Any(c => c.ToString() == remoteIPEP.ToString()))
            {
                clients.Add(remoteIPEP);
            }

            string answear = "";
            if (rnn.ToString() == message)
            {
                answear = "Player "+ remoteIPEP+" won! "+"The number was: "+rnn;
                byte[] data = Encoding.UTF8.GetBytes(answear);
                foreach(EndPoint client in clients)
                {
                    socket.SendTo(data, client);
                }
                socket.Close();
            }
            else
            {
                if(rnn < int.Parse(message))
                {
                    answear = "Number is lower than: "+message;
                }
                else
                {
                    answear = "Number is higher than: " + message;
                }
                byte[] data = Encoding.UTF8.GetBytes(answear);
                socket.SendTo(data, remoteIPEP);
            }
        }
    }
}