using System;
using System.IO;
using System.IO.Pipes;
using System.Threading.Tasks;


namespace HuflitNexus.Desktop.Core.Services

{
    public class DeepLinkEventArgs : EventArgs

    {
        public string Url { get; }


        public DeepLinkEventArgs(string url)

        {
            Url = url ?? throw new ArgumentNullException(nameof(url));
        }
    }


    /// <summary>
    ///     Manages application instance state utilizing OS-level FileShare locks and inter-process communication.
    /// </summary>
    public class SingleInstanceRouter : IDisposable

    {
        private const string PipeName = "HuflitNexus_IPC_Pipe_v2";

        private FileStream? _lockFileStream;

        private bool _isPrimaryInstance;


        public event EventHandler<DeepLinkEventArgs>? DeepLinkReceived;


        /// <summary>
        ///     Checks the system for an existing instance using a physical file lock.
        /// </summary>
        /// <returns>True if this is the primary instance; False if another instance is running.</returns>
        public bool CheckAndAcquireLock()

        {
            Console.WriteLine(
                "[APP LOG] MODULE: SingleInstanceRouter | ACTION: Checking Physical Lock | STATUS: EXECUTING");


            var lockFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "HuflitNexus", "instance.lock");


            try

            {
                var directory = Path.GetDirectoryName(lockFilePath);

                if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
                    Directory.CreateDirectory(directory);


// Attempt to open the file with exclusive access (FileShare.None).

// The operating system strictly enforces this at the kernel level across all environments.

                _lockFileStream = new FileStream(lockFilePath, FileMode.OpenOrCreate, FileAccess.ReadWrite,
                    FileShare.None);


                _isPrimaryInstance = true;

                Console.WriteLine(
                    "[APP LOG] MODULE: SingleInstanceRouter | ACTION: Physical Lock Acquired | STATUS: SUCCESS");

                StartIpcServerAsync();

                return true;
            }

            catch (IOException)

            {
// An IOException here mathematically guarantees another process holds the lock.

                _isPrimaryInstance = false;

                Console.WriteLine(
                    "[APP LOG] MODULE: SingleInstanceRouter | ACTION: Lock Denied (Secondary Instance) | STATUS: SUCCESS");

                return false;
            }
        }


        public async Task SendUrlToPrimaryAsync(string url)

        {
            if (string.IsNullOrWhiteSpace(url))
                throw new ArgumentException("URL cannot be null or empty.", nameof(url));


            Console.WriteLine(
                "[APP LOG] MODULE: SingleInstanceRouter | ACTION: Connecting to IPC Server | STATUS: EXECUTING");


            try

            {
                using var clientStream =
                    new NamedPipeClientStream(".", PipeName, PipeDirection.Out, PipeOptions.Asynchronous);

// Wait a maximum of 3 seconds for the primary instance to respond

                await clientStream.ConnectAsync(3000);


                using var writer = new StreamWriter(clientStream);

                writer.AutoFlush = true;

                await writer.WriteLineAsync(url);


                Console.WriteLine(
                    "[APP LOG] MODULE: SingleInstanceRouter | ACTION: URL transmitted successfully | STATUS: SUCCESS");
            }

            catch (TimeoutException)

            {
                Console.WriteLine(
                    "[APP LOG] MODULE: SingleInstanceRouter | ACTION: IPC Connection timeout | STATUS: FAILED");

                throw;
            }
        }


        private async void StartIpcServerAsync()

        {
            Console.WriteLine(
                "[APP LOG] MODULE: SingleInstanceRouter | ACTION: Starting IPC Server | STATUS: EXECUTING");


            try

            {
                while (_isPrimaryInstance)

                {
                    using var serverStream = new NamedPipeServerStream(PipeName, PipeDirection.In, 1,
                        PipeTransmissionMode.Byte, PipeOptions.Asynchronous);


                    await serverStream.WaitForConnectionAsync();


                    using var reader = new StreamReader(serverStream);

                    var receivedUrl = await reader.ReadLineAsync();


                    if (!string.IsNullOrWhiteSpace(receivedUrl))

                    {
                        Console.WriteLine(
                            "[APP LOG] MODULE: SingleInstanceRouter | ACTION: URL received from client | STATUS: SUCCESS");

                        DeepLinkReceived?.Invoke(this, new DeepLinkEventArgs(receivedUrl));
                    }
                }
            }

            catch (Exception ex)

            {
                Console.WriteLine(
                    $"[APP LOG] MODULE: SingleInstanceRouter | ACTION: IPC Server Error | STATUS: FAILED | ERROR: {ex.Message}");
            }
        }


        public void Dispose()

        {
            if (_isPrimaryInstance) _lockFileStream?.Dispose();
        }
    }
}


