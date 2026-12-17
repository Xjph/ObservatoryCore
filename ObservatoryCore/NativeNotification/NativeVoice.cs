using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Speech.Synthesis;
using System.Xml;
using Observatory.Framework;
using Observatory.Utils;

namespace Observatory.NativeNotification
{
    internal class NativeVoice
    {
        private readonly Queue<NotificationArgs> notificationEvents;

        public NativeVoice()
        {
            notificationEvents = new();
        }

        public void AudioHandlerEnqueue(NotificationArgs eventArgs)
        {
            try
            {
                string filename;

#if !PROTON && !LINUX
                if (SettingsManager.Current.ChimeEnabled)
#endif
                {
                    var assembly = Assembly.GetExecutingAssembly();
                    filename = Path.GetTempPath() + "ObsCore_" + Guid.NewGuid().ToString() + ".wav";
                    using Stream? ms = SettingsManager.Current.ChimeSelected switch
                    {
                        1 => assembly.GetManifestResourceStream(
                            "Observatory.Assets.ObservatoryNotification1.wav"
                        ),
                        2 => assembly.GetManifestResourceStream(
                            "Observatory.Assets.ObservatoryNotification2.wav"
                        ),
                        3 => assembly.GetManifestResourceStream(
                            "Observatory.Assets.ObservatoryNotification3.wav"
                        ),
                        4 => assembly.GetManifestResourceStream(
                            "Observatory.Assets.ObservatoryNotification4.wav"
                        ),
                        5 => assembly.GetManifestResourceStream(
                            "Observatory.Assets.ObservatoryNotification5.wav"
                        ),
                        _ => assembly.GetManifestResourceStream(
                            "Observatory.Assets.ObservatoryNotification0.wav"
                        ),
                    } ?? throw new Exception("Failed to load chime resource stream.");
                    byte[] wavData = new byte[ms.Length];
                    ms.ReadExactly(wavData);
                    ms.Close();
                    File.WriteAllBytes(filename, wavData);
                }
#if !PROTON && !LINUX
                else
                {
                    string voice = SettingsManager.Current.VoiceSelected;

                    var speech = new SpeechSynthesizer()
                    {
                        Volume = SettingsManager.Current.VoiceVolume,
                        Rate = SettingsManager.Current.VoiceRate,
                    };
                    speech.InjectOneCoreVoices();
                    speech.SelectVoice(voice);
                    filename = Path.GetTempPath() + "ObsCore_" + Guid.NewGuid().ToString() + ".wav";
                    speech.SetOutputToWaveFile(filename);
                    var notification = eventArgs;

                    if (!AudioHandler.GetInstance.HasMatching(notification))
                    {
                        if (notification.TitleSsml?.Length > 0)
                        {
                            string ssml = AddVoiceToSsml(notification.TitleSsml, voice);
                            speech.SpeakSsml(ssml);
                        }
                        else
                        {
                            speech.Speak(notification.Title);
                        }
                    }

                    if (notification.DetailSsml?.Length > 0)
                    {
                        string ssml = AddVoiceToSsml(notification.DetailSsml, voice);
                        speech.SpeakSsml(ssml);
                    }
                    else
                    {
                        speech.Speak(notification.Detail);
                    }
                    speech.Dispose();
                }
#endif
                AudioHandler.GetInstance.EnqueueAndPlay(
                    filename,
                    new() { DeleteAfterPlay = true },
                    eventArgs
                );
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        private static string AddVoiceToSsml(string ssml, string voiceName)
        {
            XmlDocument ssmlDoc = new();
            ssmlDoc.LoadXml(ssml);

            var ssmlNamespace = ssmlDoc.DocumentElement?.NamespaceURI;
            XmlNamespaceManager ssmlNs = new(ssmlDoc.NameTable);
            ssmlNs.AddNamespace("ssml", ssmlNamespace ?? string.Empty);

            var voiceNode = ssmlDoc.SelectSingleNode("/ssml:speak/ssml:voice", ssmlNs);

            var voiceNameNode = voiceNode?.Attributes?.GetNamedItem("name");
            voiceNameNode?.Value = voiceName;

            return ssmlDoc.OuterXml;
        }
    }
}
