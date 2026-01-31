using Unity.Collections;
using Unity.Netcode;

namespace ExPresSXR.Multiplayer.InGame.Multimedia
{
    public struct MultimediaSynchronizerData : INetworkSerializable
    {
        public float streamTime;
        public float speed;
        public double sendTime;
        public bool isPlaying;
        public FixedString64Bytes clipName;

        public MultimediaSynchronizerData(float streamTime, float speed, double sendTime, bool isPlaying, FixedString64Bytes clipName)
        {
            this.streamTime = streamTime;
            this.speed = speed;
            this.sendTime = sendTime;
            this.isPlaying = isPlaying;
            this.clipName = clipName;
        }

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref streamTime);
            serializer.SerializeValue(ref speed);
            serializer.SerializeValue(ref sendTime);
            serializer.SerializeValue(ref isPlaying);
            serializer.SerializeValue(ref clipName);
        }
    }
}
