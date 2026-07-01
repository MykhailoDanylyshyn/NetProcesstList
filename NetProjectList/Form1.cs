using ClassLibraryMyCommand;
using ClassLibraryMyProcess;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NetProjectList
{
    public partial class Form1 : Form
    {
        Socket sock;

        public Form1()
        {
            InitializeComponent();
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;

            listView1.Columns.Add("ID", 100);
            listView1.Columns.Add("Name", 250);
        }

        private async void Connect()
        {
            await Task.Run(() =>
            {
                try
                {
                    IPAddress ipAddr = IPAddress.Parse(textBox1.Text);
                    IPEndPoint ipEndPoint = new IPEndPoint(ipAddr, 49152);

                    sock = new Socket(
                        AddressFamily.InterNetwork,
                        SocketType.Stream,
                        ProtocolType.Tcp);

                    sock.Connect(ipEndPoint);

                    MessageBox.Show("Підключення успішне");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Клієнт (підключення): " + ex.Message);
                }
            });
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Connect();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Клієнт (Connect): " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (sock == null || !sock.Connected)
                {
                    MessageBox.Show("Немає підключення до сервера");
                    return;
                }

                MyCommandClass command = new MyCommandClass("List Processes");

                byte[] data = JsonSerializer.SerializeToUtf8Bytes(command);

                SendData(sock, data);

                byte[] response = ReceiveData(sock);

                List<MyProcessClass>? processes =
                    JsonSerializer.Deserialize<List<MyProcessClass>>(response);

                if (processes == null)
                    return;

                listView1.Items.Clear();

                foreach (MyProcessClass process in processes)
                {
                    ListViewItem item = new ListViewItem(process.Id.ToString());
                    item.SubItems.Add(process.Name);

                    listView1.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Клієнт (List Processes): " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (sock == null || !sock.Connected)
                {
                    MessageBox.Show("Немає підключення до сервера");
                    return;
                }

                if (listView1.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Виберіть процес");
                    return;
                }

                int processId = int.Parse(listView1.SelectedItems[0].Text);

                MyCommandClass command =
                    new MyCommandClass("Kill Process", processId);

                byte[] data = JsonSerializer.SerializeToUtf8Bytes(command);

                SendData(sock, data);

                byte[] response = ReceiveData(sock);

                string? result =
                    JsonSerializer.Deserialize<string>(response);

                MessageBox.Show(result);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Клієнт (Kill Process): " + ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (sock == null || !sock.Connected)
                {
                    MessageBox.Show("Немає підключення до сервера");
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBox2.Text))
                {
                    MessageBox.Show("Вкажіть шлях до програми");
                    return;
                }

                MyCommandClass command =
                    new MyCommandClass("Create Process", textBox2.Text);

                byte[] data = JsonSerializer.SerializeToUtf8Bytes(command);

                SendData(sock, data);

                byte[] response = ReceiveData(sock);

                string? result =
                    JsonSerializer.Deserialize<string>(response);

                MessageBox.Show(result);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Клієнт (Create Process): " + ex.Message);
            }
        }

        private byte[] ReceiveData(Socket socket)
        {
            byte[] lengthBuffer = new byte[4];

            ReceiveAll(socket, lengthBuffer, 4);

            int length = BitConverter.ToInt32(lengthBuffer, 0);

            byte[] data = new byte[length];

            ReceiveAll(socket, data, length);

            return data;
        }

        static void ReceiveAll(Socket socket, byte[] buffer, int length)
        {
            int received = 0;

            while (received < length)
            {
                int bytes = socket.Receive(
                    buffer,
                    received,
                    length - received,
                    SocketFlags.None);

                if (bytes == 0)
                    throw new Exception("Клієнт відключився");

                received += bytes;
            }
        }
        private void SendData(Socket socket, byte[] data)
        {
            byte[] length = BitConverter.GetBytes(data.Length);

            socket.Send(length);
            socket.Send(data);
        }
    }
}