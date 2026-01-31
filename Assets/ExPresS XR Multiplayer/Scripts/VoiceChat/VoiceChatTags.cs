using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ExPresSXR.Multiplayer.VoiceChat
{
    public class VoiceChatTags : MonoBehaviour
    {
        public const string PEER_INIT = "PEER_INIT";
        public const string PEER_JOINED = "PEER_JOINED";
        public const string PEER_LEFT = "PEER_LEFT";
        public const string AUDIO_FRAME = "AUDIO_FRAME";
        public const string VOICE_SETTINGS = "VOICE_SETTINGS";
    }
}