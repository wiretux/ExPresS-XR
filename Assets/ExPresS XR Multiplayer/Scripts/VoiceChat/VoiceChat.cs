using Adrenak.UniMic;
using Adrenak.UniVoice;
using Adrenak.UniVoice.Filters;
using Adrenak.UniVoice.Inputs;
using Adrenak.UniVoice.Outputs;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ExPresSXR.Multiplayer.VoiceChat
{
    public class VoiceChat : NetworkBehaviour
    {
        const string TAG = "[BasicUniVoiceSetupSample]";
        public static VoiceChat Singelton { get; private set; }

        public VoiceChatRPCS RPCS { get; private set; }

        /// <summary>
        /// Whether UniVoice has been setup successfully. This field will return true if the setup was successful.
        /// It runs on both server and client.
        /// </summary>
        public bool HasSetUp { get; private set; }

        /// <summary>
        /// The server object.
        /// </summary>
        public IAudioServer<int> AudioServer { get; private set; }

        /// <summary>
        /// The client session.
        /// </summary>
        public ClientSession<int> ClientSession { get; private set; }

        //[SerializeField] bool useRNNoise4UnityIfAvailable = true;

        [SerializeField] bool useConcentusEncodeAndDecode = true;
        [SerializeField] bool PushToTalk = true;

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            Singelton = this;
            StartVoiceChat();
        }

        public void StartVoiceChat()
        {
            Debug.Log($"Stated VC");
            if (HasSetUp)
            {
                Debug.unityLogger.Log(LogType.Log, TAG, "UniVoice is already set up. Ignoring...");
                return;
            }
            HasSetUp = Setup();

            // Turn the sending of Mic Data off if push to talk is enabled
            // TODO Maybe also turn off mic here
            if (PushToTalk && NetworkManager.Singleton.IsClient)
            {
                TurnMicOff();
            }
        }

        bool Setup()
        {
            Debug.unityLogger.Log(LogType.Log, TAG, "Trying to setup UniVoice");

            bool failed = false;

            //Trying to setup the Rpc network component
            RPCS = GetComponent<VoiceChatRPCS>();
            if (RPCS == null)
                failed = true;

            // Set setup the AudioServer and ClientSession on ALL builds. This means that you'd
            // have a ClientSession on a dedicated server, even though there's not much you can do with it.
            // Similarly, a client would also have an AudioServer object. But it would just be inactive.
            // This sample is for ease of use and to get something working quickly, so we don't bother
            // with these minor details. Note that doing so does not have any performance implications
            // so you can do this, so you could keep this approach without any tradeoffs.
            if (!failed && (NetworkManager.Singleton.IsHost || NetworkManager.Singleton.IsServer))
            {
                var createdAudioServer = SetupAudioServer();
                if (!createdAudioServer)
                {
                    Debug.unityLogger.Log(LogType.Error, TAG, "Could not setup UniVoice server.");
                    failed = true;
                }
            }

            if (!failed && (NetworkManager.Singleton.IsClient || NetworkManager.Singleton.IsHost))
            {
                var setupAudioClient = SetupClientSession();
                if (!setupAudioClient)
                {
                    Debug.unityLogger.Log(LogType.Error, TAG, "Could not setup UniVoice client.");
                    failed = true;
                }
            }

            if (!failed)
                Debug.unityLogger.Log(LogType.Log, TAG, "UniVoice successfully setup!");
            else
                Debug.unityLogger.Log(LogType.Error, TAG, $"Refer to the notes on top of {typeof(VoiceChat).Name}.cs for setup instructions.");
            return !failed;
        }

        bool SetupAudioServer()
        {
            // ---- CREATE AUDIO SERVER AND SUBSCRIBE TO EVENTS TO PRINT LOGS ----
            // We create a server. If this code runs in server mode, MirrorServer will take care
            // or automatically handling all incoming messages. On a device connecting as a client,
            // this code doesn't do anything.
            AudioServer = new VoiceChatServer();
            Debug.unityLogger.Log(LogType.Log, TAG, "Created NGOServer object");

            AudioServer.OnServerStart += () =>
            {
                Debug.unityLogger.Log(LogType.Log, TAG, "Server started");
            };

            AudioServer.OnServerStop += () =>
            {
                Debug.unityLogger.Log(LogType.Log, TAG, "Server stopped");
            };
            return true;
        }

        bool SetupClientSession()
        {
            // ---- CREATE AUDIO CLIENT AND SUBSCRIBE TO EVENTS ----
            IAudioClient<int> client = new VoiceChatClient();
            client.OnJoined += (id, peerIds) =>
            {
                Debug.unityLogger.Log(LogType.Log, TAG, $"You are Peer ID {id} your peers are {string.Join(", ", peerIds)}");
            };

            client.OnLeft += () =>
            {
                Debug.unityLogger.Log(LogType.Log, TAG, "You left the chatroom");
            };

            // When a peer joins, we instantiate a new peer view 
            client.OnPeerJoined += id =>
            {
                Debug.unityLogger.Log(LogType.Log, TAG, $"Peer {id} joined");
            };

            // When a peer leaves, destroy the UI representing them
            client.OnPeerLeft += id =>
            {
                Debug.unityLogger.Log(LogType.Log, TAG, $"Peer {id} left");
            };

            Debug.unityLogger.Log(LogType.Log, TAG, "Created NGOClient object");

            // ---- CREATE AUDIO INPUT ----
            IAudioInput input;
            // Since in this sample we use microphone input via UniMic, we first check if there
            // are any mic devices available.
            Mic.Init(); // Must do this to use the Mic class
            if (Mic.AvailableDevices.Count == 0)
            {
                Debug.unityLogger.Log(LogType.Log, TAG, "Device has no microphones." +
                "Will only be able to hear other clients, cannot send any audio.");
                input = new EmptyAudioInput();
                Debug.unityLogger.Log(LogType.Log, TAG, "Created EmptyAudioInput");
            }
            else
            {
                // Get the first recording device that we have available and start it.
                // Then we create a UniMicInput instance that requires the mic object
                // For more info on UniMic refer to https://www.github.com/adrenak/unimic
                var mic = Mic.AvailableDevices[0];
                mic.StartRecording(20);
                Debug.unityLogger.Log(LogType.Log, TAG, "Started recording with Mic device named." +
                mic.Name + $" at frequency {mic.SamplingFrequency} with frame duration {mic.FrameDurationMS} ms.");
                input = new UniMicInput(mic);
                Debug.unityLogger.Log(LogType.Log, TAG, "Created UniMicInput");
            }

            // ---- CREATE AUDIO OUTPUT FACTORY ----
            IAudioOutputFactory outputFactory;
            // We want the incoming audio from peers to be played via the StreamedAudioSourceOutput
            // implementation of IAudioSource interface. So we get the factory for it.
            outputFactory = new StreamedAudioSourceOutput.Factory();
            Debug.unityLogger.Log(LogType.Log, TAG, "Using StreamedAudioSourceOutput.Factory as output factory");

            // ---- CREATE CLIENT SESSION AND ADD FILTERS TO IT ----
            // With the client, input and output factory ready, we create create the client session
            ClientSession = new ClientSession<int>(client, input, outputFactory);
            Debug.unityLogger.Log(LogType.Log, TAG, "Created session");

            /*#if UNIVOICE_FILTER_RNNOISE4UNITY
                        if(useRNNoise4UnityIfAvailable) {
                            // RNNoiseFilter to remove noise from captured audio
                            session.InputFilters.Add(new RNNoiseFilter());
                            Debug.unityLogger.Log(LogType.Log, TAG, "Registered RNNoiseFilter as an input filter");
                        }
            #endif*/

            if (useConcentusEncodeAndDecode)
            {
                // ConcentureEncoder filter to encode captured audio that reduces the audio frame size
                ClientSession.InputFilters.Add(new ConcentusEncodeFilter());
                Debug.unityLogger.Log(LogType.Log, TAG, "Registered ConcentusEncodeFilter as an input filter");

                // For incoming audio register the ConcentusDecodeFilter to decode the encoded audio received from other clients 
                ClientSession.AddOutputFilter<ConcentusDecodeFilter>(() => new ConcentusDecodeFilter());
                Debug.unityLogger.Log(LogType.Log, TAG, "Registered ConcentusDecodeFilter as an output filter");
            }

            return true;
        }

        void Update()
        {
            Singelton = this;
        }

        void TurnMicOn()
        {
            ClientSession.InputEnabled = true;
        }

        void TurnMicOff()
        {
            ClientSession.InputEnabled = false;
        }

        public void OnPushToTalk(InputValue value)
        {
            if (!HasSetUp)
                return;
            if (value.isPressed)
            {
                Debug.Log("mic on");
                if (PushToTalk)
                    TurnMicOn();

            }
            else
            {
                Debug.Log("mic off");
                if (PushToTalk)
                    TurnMicOff();
            }
        }
    }
}