using UnityEngine;
using UnityEngine.Video;

namespace ExPresSXR.Multiplayer.Demo
{
    public class FloppyInfo : MonoBehaviour
    {
        public VideoClip intro;
        public int intro_speed = 1;

        public VideoClip main;
        public int main_speed = 1;

        public bool loop;
        public string title;
        public string description;
    }
}