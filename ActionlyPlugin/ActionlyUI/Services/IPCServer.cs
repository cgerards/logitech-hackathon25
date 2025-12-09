using System;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ActionlyUI.Models;

namespace ActionlyUI.Services
{
    public class IPCServer
    {
        private readonly string _pipeName = "ActionlyUI_Pipe";
        private NamedPipeServerStream? _pipeServer;
        private CancellationTokenSource? _cts;

        public event EventHandler<UIMessage>? MessageReceived;
        public event EventHandler<UIResponse>? ResponseReady;

        public async Task StartAsync()
        {
            _cts = new CancellationTokenSource();

            while (!_cts.Token.IsCancellationRequested)
            {
                try
                {
                    _pipeServer = new NamedPipeServerStream(
                        _pipeName,
                        PipeDirection.InOut,
                        1,
                        PipeTransmissionMode.Message,
                        PipeOptions.Asynchronous);

                    Console.WriteLine($"[IPCServer] Waiting for connection on pipe: {_pipeName}");
                    await _pipeServer.WaitForConnectionAsync(_cts.Token);
                    Console.WriteLine("[IPCServer] Client connected");

                    await HandleClientAsync(_pipeServer, _cts.Token);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[IPCServer] Error: {ex.Message}");
                    await Task.Delay(1000);
                }
                finally
                {
                    _pipeServer?.Dispose();
                }
            }
        }

        private async Task HandleClientAsync(NamedPipeServerStream pipe, CancellationToken ct)
        {
            try
            {
                using var reader = new StreamReader(pipe, Encoding.UTF8, leaveOpen: true);
                using var writer = new StreamWriter(pipe, Encoding.UTF8, leaveOpen: true) { AutoFlush = true };

                while (pipe.IsConnected && !ct.IsCancellationRequested)
                {
                    var message = await reader.ReadLineAsync();
                    if (string.IsNullOrEmpty(message))
                        break;

                    Console.WriteLine($"[IPCServer] Received: {message}");

                    var uiMessage = JsonSerializer.Deserialize<UIMessage>(message);
                    if (uiMessage != null)
                    {
                        MessageReceived?.Invoke(this, uiMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[IPCServer] HandleClient error: {ex.Message}");
            }
        }

        public async Task SendResponseAsync(UIResponse response)
        {
            if (_pipeServer?.IsConnected == true)
            {
                try
                {
                    var json = JsonSerializer.Serialize(response);
                    using var writer = new StreamWriter(_pipeServer, Encoding.UTF8, leaveOpen: true) { AutoFlush = true };
                    await writer.WriteLineAsync(json);
                    Console.WriteLine($"[IPCServer] Sent response: {json}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[IPCServer] SendResponse error: {ex.Message}");
                }
            }
        }

        public void Stop()
        {
            _cts?.Cancel();
            _pipeServer?.Dispose();
        }
    }
}
