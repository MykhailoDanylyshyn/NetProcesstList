using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading.Tasks;
using ClassLibraryMyCommand;
using ClassLibraryMyProcess;

class Program
{
    static void Main()
    {
        Accept();
        Console.ReadLine();
    }

    static async void Accept()
    {
        await Task.Run(() =>
        {
            try
            {
                IPEndPoint ipEndPoint = new IPEndPoint(IPAddress.Any, 49152);

                Socket listener = new Socket(
                    AddressFamily.InterNetwork,
                    SocketType.Stream,
                    ProtocolType.Tcp);

                listener.Bind(ipEndPoint);
                listener.Listen(10);

                Console.WriteLine("Сервер запущено. Очікування підключення...");

                while (true)
                {
                    Socket handler = listener.Accept();

                    Console.WriteLine($"Клієнт підключився: {handler.RemoteEndPoint}");

                    Receive(handler);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Сервер: " + ex.Message);
            }
        });
    }

    static async void Receive(Socket handler)
    {
        await Task.Run(() =>
        {
            try
            {
                while (true)
                {
                    // Отримуємо довжину повідомлення
                    byte[] lengthBuffer = new byte[4];
                    ReceiveAll(handler, lengthBuffer, 4);

                    int length = BitConverter.ToInt32(lengthBuffer, 0);

                    // Отримуємо JSON
                    byte[] dataBuffer = new byte[length];
                    ReceiveAll(handler, dataBuffer, length);

                    MyCommandClass? command =
                        JsonSerializer.Deserialize<MyCommandClass>(dataBuffer);

                    if (command == null)
                        continue;

                    Console.WriteLine(command);

                    switch (command.NameOfCommand)
                    {
                        case "List Processes":
                            {
                                List<MyProcessClass> processList = new();

                                foreach (Process p in Process.GetProcesses())
                                {
                                    processList.Add(new MyProcessClass
                                    {
                                        Id = p.Id,
                                        Name = p.ProcessName
                                    });
                                }

                                SendObject(handler, processList);

                                break;
                            }

                        case "Create Process":
                            {
                                Process.Start(command.Path);

                                SendObject(handler, "OK");

                                break;
                            }

                        case "Kill Process":
                            {
                                Process proc = Process.GetProcessById(command.ProcessId);

                                proc.Kill();
                                proc.WaitForExit();

                                SendObject(handler, "OK");

                                break;
                            }

                        default:
                            {
                                SendObject(handler, "Unknown command");
                                break;
                            }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Сервер: " + ex.Message);

                try
                {
                    handler.Shutdown(SocketShutdown.Both);
                }
                catch
                {
                }

                handler.Close();
            }
        });
    }

    static void SendObject<T>(Socket socket, T obj)
    {
        byte[] data = JsonSerializer.SerializeToUtf8Bytes(obj);

        byte[] length = BitConverter.GetBytes(data.Length);

        socket.Send(length);
        socket.Send(data);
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
}