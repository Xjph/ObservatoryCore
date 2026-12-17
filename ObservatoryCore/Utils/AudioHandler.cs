using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Observatory.Framework;
using Observatory.Framework.ParameterTypes;
using Observatory.PluginManagement;
using SoundFlow.Abstracts.Devices;
using SoundFlow.Backends.MiniAudio;
using SoundFlow.Components;
using SoundFlow.Enums;
using SoundFlow.Providers;
using SoundFlow.Structs;

namespace Observatory.Utils
{
    internal class AudioHandler : ConcurrentQueue<AudioTaskData>
    {
        public static AudioHandler GetInstance
        {
            get { return _instance.Value; }
        }

        public static string PluginPath =
            $"{AppDomain.CurrentDomain.BaseDirectory}{Path.DirectorySeparatorChar}plugins";

        private static readonly Lazy<AudioHandler> _instance = new Lazy<AudioHandler>(
            NewAudioHandler
        );

        private static AudioHandler NewAudioHandler()
        {
            return new AudioHandler();
        }

        private bool processingQueue = false;
        private readonly MiniAudioEngine _audioEngine = new();
        private DeviceInfo _currentDeviceInfo;
        private AudioPlaybackDevice? _currentDevice;

        private ConcurrentDictionary<Guid, AudioTaskData> audioTasks = new();

        internal Task EnqueueAndPlay(
            string filePath,
            AudioOptions options,
            NotificationArgs? args = null
        )
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                Debug.WriteLine(
                    $"Attempted to enqueue and play a empty or non-existant file: {filePath}; (instantly? {options.Instant}"
                );
                return Task.CompletedTask;
            }

            if (!options.Instant)
            {
                AudioTaskData taskData = new()
                {
                    Id = Guid.NewGuid(),
                    FilePath = filePath,
                    Options = options,
                    Args = args,
                };
                audioTasks.TryAdd(taskData.Id, taskData);
                Enqueue(taskData);

                if (!processingQueue)
                {
                    processingQueue = true;

                    return Task.Run(() =>
                    {
                        try
                        {
                            while (TryDequeue(out AudioTaskData? audioTask))
                            {
                                PlayAudioFile(audioTask);
                            }

                            processingQueue = false;
                        }
                        catch (Exception ex)
                        {
                            processingQueue = false;
                            ErrorReporter.ShowErrorPopup(
                                "Audio Playback Error (queued)",
                                [(ex.Message, ex.StackTrace ?? string.Empty)]
                            );
                        }
                    });
                }
                else
                {
                    return Task.Run(() =>
                    {
                        try
                        {
                            while (audioTasks.ContainsKey(taskData.Id))
                            {
                                Thread.Sleep(250);
                            }
                        }
                        catch (Exception ex)
                        {
                            ErrorReporter.ShowErrorPopup(
                                "Audio Playback Error (queue_wait)",
                                [(ex.Message, ex.StackTrace ?? string.Empty)]
                            );
                        }
                    });
                }
            }
            else
            {
                return Task.Run(() =>
                {
                    PlayAudioFile(
                        new()
                        {
                            Id = Guid.Empty,
                            FilePath = filePath,
                            Options = options,
                            Args = args,
                        }
                    );
                });
            }
        }

        internal bool HasMatching(NotificationArgs arg)
        {
            return audioTasks
                .Values.Where(d =>
                    d.Args != null && d.Args.Title.Trim().ToLower() == arg.Title.Trim().ToLower()
                )
                .Any();
        }

        private void PlayAudioFile(AudioTaskData audioTask)
        {
            try
            {
                if (
                    !File.Exists(audioTask.FilePath)
                    || new FileInfo(audioTask.FilePath).Length == 0
                )
                    return;

                Debug.WriteLine(
                    $"[Core AH][{Thread.CurrentThread.ManagedThreadId}; {DateTime.Now.ToString("mm:ss.ffff")}] Playing audio file: {audioTask.FilePath}"
                );
                var format = AudioFormat.DvdHq;
                _audioEngine.UpdateAudioDevicesInfo();
                if (SettingsManager.Current.AudioDevice != _currentDeviceInfo.Name)
                {
                    _currentDeviceInfo = _audioEngine.PlaybackDevices.FirstOrDefault(d =>
                        d.Name == SettingsManager.Current.AudioDevice
                    );
                    _currentDevice = _audioEngine.InitializePlaybackDevice(
                        _currentDeviceInfo,
                        format
                    );
                }

                if (_currentDevice == null)
                {
                    ErrorReporter.ShowErrorPopup(
                        "Audio Playback Error",
                        [("No audio device found.", "Please check your audio settings.")]
                    );
                    return;
                }

                using (var file = File.OpenRead(audioTask.FilePath))
                using (var data = new StreamDataProvider(_audioEngine, format, file))
                {
                    var player = new SoundPlayer(_audioEngine, format, data);
                    _currentDevice.MasterMixer.AddComponent(player);
                    _currentDevice.Start();
                    player.Play();

                    while (player.State == PlaybackState.Playing)
                    {
                        Thread.Sleep(250);
                    }
                    if (!audioTask.Options.Instant && audioTask.Id != Guid.Empty) // Ignore "instant" plays which weren't tracked.
                        audioTasks.TryRemove(new(audioTask.Id, audioTask));

                    if (audioTask.Options.DeleteAfterPlay)
                    {
                        file.Close(); // Ensure the file is not open before attempting to delete it.
                        try
                        {
                            File.Delete(audioTask.FilePath);
                        }
                        catch (Exception deleteEx)
                        {
                            // Ignore for now. Yes, this will result in some files being leaked.
                            // TODO: Clean up on app close?
                            Debug.WriteLine(
                                $"Unable to clean up file {audioTask.FilePath} due to error: {deleteEx.Message}"
                            );
                        }
                    }
                }
                ;
            }
            catch (Exception ex)
            {
                ErrorReporter.ShowErrorPopup(
                    "Audio Playback Error",
                    [(ex.Message, ex.StackTrace ?? string.Empty)]
                );
            }
        }

        public List<string> GetDevices()
        {
            _audioEngine.UpdateAudioDevicesInfo();
            var devices = _audioEngine.PlaybackDevices.Select(d => d.Name).ToList();
            // Indexing starts with default device as -1
            // for (int n = -1; n < WaveOut.DeviceCount; n++)
            // {
            //     try
            //     {
            //         var deviceName = WaveOut.GetCapabilities(n).ProductName;
            //         if (deviceName == "Microsoft Sound Mapper")
            //             deviceName = "Default Audio Device";
            //         devices.Add(deviceName);
            //     }
            //     catch
            //     {
            //         // -1 potentially not present, ignore and continue
            //     }
            // }

            if (devices.Count == 0)
                devices.Add("--No Audio Devices Present--");

            return devices;
        }

        public int GetDeviceIndex(string deviceName) => GetDevices().IndexOf(deviceName);

        public string GetDeviceName(int deviceIndex)
        {
            var devices = GetDevices();
            if (devices.Count <= deviceIndex)
                return devices.FirstOrDefault(string.Empty);
            else
                return devices[deviceIndex];
        }

        public string GetFirstDevice() => GetDevices().FirstOrDefault(string.Empty);
    }

    internal class AudioTaskData
    {
        public Guid Id { get; set; }
        public required string FilePath { get; set; }
        public required AudioOptions Options { get; set; }
        public NotificationArgs? Args { get; set; }
    }
}
