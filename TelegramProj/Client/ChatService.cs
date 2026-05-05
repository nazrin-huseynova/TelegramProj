
using NAudio.Wave;
using PhoneNumbers;
using SixLabors.ImageSharp;
using System.Diagnostics;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using TelegramProj.Domain.Enums;
using TelegramProj.Domain.Models;
using TelegramProj.Domain.Repository;

public class ChatService
{
 
    public  TcpClient? TcpClient = new TcpClient();
    public static NetworkStream? stream;
    private readonly IUserRepository _repo;

   
    public ChatService(IUserRepository repo)
    {
        _repo = repo;
    }

    public async Task StartClient(User currentUser)
    {
        try
        {
            if (TcpClient == null || !TcpClient.Connected)
            {
          
                await TcpClient!.ConnectAsync("127.0.0.1", 27001);
                stream = TcpClient.GetStream();
                Console.WriteLine("[System] Connected to Server succesfully.");

                var authMessage = new Message
                {
                    FromId = currentUser.Id,
                    Type = MessageType.Text,
                    MessageContainer = Encoding.UTF8.GetBytes("IDENTIFY")
                };
                await SendPacketAsync(authMessage, stream);
                _ = Task.Run(async () => await RecieveMessageAsync());
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("[Error] Connecting to service failed: " + ex.Message);
        }
    }

    public async Task SendMessage(User sender, User receiver)
    {
        if (TcpClient == null || !TcpClient.Connected)
            await StartClient(sender);

        Console.Clear();
        Console.WriteLine($"--- Chat with {receiver.Username.Trim()} ---");

        var message = new Message
        {
            Id = Guid.NewGuid(),
            FromId = sender.Id,
            ToId = receiver.Id,
            Time = DateTime.UtcNow,
            ChatId = CreateChatId(sender.Id, receiver.Id),
            FromUser = null,
            Chat = null
        };

        var allowedTypes = new[]
        {
        MessageType.Text,
        MessageType.Image,
        MessageType.Video,
        MessageType.Audio,
        MessageType.Document,
        MessageType.Contact
    };

        foreach (var t in allowedTypes)
            Console.WriteLine($"{(int)t} - {t}");

        Console.Write("Type: ");
        var input = Console.ReadLine();

        if (!int.TryParse(input, out int type) ||
            !Enum.IsDefined(typeof(MessageType), type))
            message.Type = MessageType.Text;
        else
            message.Type = (MessageType)type;

        bool ok = false;

        switch (message.Type)
        {
            case MessageType.Text:
                {
                    Console.Write("Message: ");
                    var text = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        message.MessageContainer = Encoding.UTF8.GetBytes(text);
                        ok = true;
                    }
                    break;
                }

            case MessageType.Image:
            case MessageType.Video:
            case MessageType.Document:
                {
                    Console.Write("File path or URL: ");
                    var inputPath = Console.ReadLine();

                    var data = await LoadFileAsync(inputPath);

                    if (data != null && data.Length > 0)
                    {
                        message.MessageContainer = data;
                        ok = true;
                    }
                    else
                    {
                        Console.WriteLine("Invalid file or URL!");
                    }
                    break;
                }

          
            case MessageType.Audio:
                {
                    Console.WriteLine("Recording... Press ESC to stop");

                    using var ms = new MemoryStream();

                    using var wave = new WaveInEvent
                    {
                        WaveFormat = new WaveFormat(16000, 16, 1),
                        DeviceNumber = 0
                    };

                    wave.DataAvailable += (s, a) =>
                    {
                        ms.Write(a.Buffer, 0, a.BytesRecorded);
                    };

                    wave.RecordingStopped += (s, a) =>
                    {
                        Console.WriteLine("Recording stopped");
                    };

                    int micBytes = 0;

                    wave.DataAvailable += (s, a) =>
                    {
                        micBytes += a.BytesRecorded;
                    };

                    wave.StartRecording();

                    Console.WriteLine("Speak now...");

                    while (true)
                    {
                        if (Console.KeyAvailable)
                        {
                            var key = Console.ReadKey(true).Key;
                            if (key == ConsoleKey.Escape)
                                break;
                        }

                        await Task.Delay(50);
                    }

                    wave.StopRecording();

                    Console.WriteLine($"Mic bytes received: {micBytes}");
                    Console.WriteLine($"Audio saved bytes: {ms.Length}");

                    message.MessageContainer = ms.ToArray();
                    ok = message.MessageContainer.Length > 0;

                    if (!ok)
                        Console.WriteLine(" No audio captured!");

                    break;
                }
            case MessageType.Contact:
                {
                    Console.Write("Name: ");
                    var name = Console.ReadLine();

                    Console.Write("Phone: +");
                    var phone = "+" + Console.ReadLine();

                    if (await CheckContactAsync(phone))
                    {
                        message.MessageContainer =
                            Encoding.UTF8.GetBytes($"{name}:{phone}");
                        ok = true;
                    }
                    break;
                }
        }

        if (!ok)
        {
            Console.WriteLine("[Cancelled]");
            return;
        }

        await SendPacketAsync(message, stream!);
        Console.WriteLine("[Sent]");
    }
    public async Task RecieveMessageAsync()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles
        };

        while (TcpClient?.Connected == true)
        {
            try
            {
                byte[] sizeBuffer = new byte[4];
                await stream!.ReadExactlyAsync(sizeBuffer, 0, 4);

                int size = BitConverter.ToInt32(sizeBuffer, 0);
                if (size <= 0) continue;

                byte[] buffer = new byte[size];
                await stream.ReadExactlyAsync(buffer, 0, size);

                var msg = JsonSerializer.Deserialize<Message>(buffer, options);
                if (msg == null) continue;

                var sender = _repo.GetById(msg.FromId);
                string name = sender?.Username ?? "Unknown";

                switch (msg.Type)
                {
                    case MessageType.Text:
                        Console.WriteLine($"[{name}]: {Encoding.UTF8.GetString(msg.MessageContainer)}");
                        break;

                    case MessageType.Image:
                        {
                            var path = Path.Combine(Environment.CurrentDirectory, $"{msg.Id}.png");
                            await File.WriteAllBytesAsync(path, msg.MessageContainer);

                            Process.Start(new ProcessStartInfo
                            {
                                FileName = path,
                                UseShellExecute = true
                            });
                            break;
                        }

                    case MessageType.Video:
                        {
                            var path = Path.Combine(Environment.CurrentDirectory, $"{msg.Id}.mp4");
                            await File.WriteAllBytesAsync(path, msg.MessageContainer);

                            Process.Start(new ProcessStartInfo
                            {
                                FileName = path,
                                UseShellExecute = true
                            });
                            break;
                        }

                    case MessageType.Audio:
                        {
                            using var ms = new MemoryStream(msg.MessageContainer);

                            using var outputDevice = new WaveOutEvent();

                            using var reader = new RawSourceWaveStream(
                                ms,
                                new WaveFormat(16000, 16, 1) 
                            );

                            outputDevice.Init(reader);
                            outputDevice.Play();

                            Console.WriteLine("Playing audio...");

                            while (outputDevice.PlaybackState == PlaybackState.Playing)
                                await Task.Delay(100);

                            break;
                        }

                    case MessageType.Document:
                        {
                            var path = Path.Combine(Environment.CurrentDirectory, $"{msg.Id}.bin");
                            await File.WriteAllBytesAsync(path, msg.MessageContainer);

                            Process.Start(new ProcessStartInfo
                            {
                                FileName = path,
                                UseShellExecute = true
                            });
                            break;
                        }

                    case MessageType.Contact:
                        Console.WriteLine($"Contact: {Encoding.UTF8.GetString(msg.MessageContainer)}");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Receive Error: {ex.Message}");
            }
        }
    }
    private async Task<byte[]?> LoadFileAsync(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return null;

        // 1. URL
        if (Uri.TryCreate(input, UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
        {
            using HttpClient client = new HttpClient();
            return await client.GetByteArrayAsync(uri);
        }

        // 2. Local file
        if (File.Exists(input))
        {
            return await File.ReadAllBytesAsync(input);
        }

        return null;
    }
    private Guid CreateChatId(Guid senderId, Guid receiverId)
    {
        var ordered = new List<Guid> { senderId, receiverId }
            .OrderBy(x => x)
            .ToList();


        string combined = ordered[0].ToString("N") + ordered[1].ToString("N");

 
        return Guid.Parse(combined.Substring(0, 32));
    }
    public async Task SendPacketAsync(Message message, Stream stream)
    {
  
        var options = new JsonSerializerOptions
        {
            ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles
        };


        byte[] packet = JsonSerializer.SerializeToUtf8Bytes(message, options);
        byte[] length = BitConverter.GetBytes(packet.Length);

    
        await stream.WriteAsync(length, 0, length.Length);
        await stream.WriteAsync(packet, 0, packet.Length);
        await stream.FlushAsync();
    }


    public async Task<bool> CheckContactAsync(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone) || !phone.StartsWith("+"))
        {
            Console.WriteLine("Invalid format: Number must start with '+' followed by country code.");
            return false;
        }

        var phoneUtil = PhoneNumberUtil.GetInstance();

        try
        {
            var parsedNumber = phoneUtil.Parse(phone, null);

            if (phoneUtil.IsValidNumber(parsedNumber))
            {
                return true;
            }
        }
        catch (NumberParseException)
        {
            Console.WriteLine("Invalid phone number format: Unable to parse the number.");
        }

        Console.WriteLine("Invalid phone number format.");
        return false;
    }


}

