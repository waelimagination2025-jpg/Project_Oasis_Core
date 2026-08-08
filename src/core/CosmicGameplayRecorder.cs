using Godot;
using System;
using System.IO;

namespace Oasis.Media
{
    public partial class CosmicGameplayRecorder : Node
    {
        [Signal] public delegate void RecordingStoppedEventHandler(string videoPath);

        private bool _isRecording = false;
        private string _videoPath = "";

        public void StartGameplayCapture()
        {
            if (_isRecording) return;
            _isRecording = true;
            _videoPath = Path.Combine(OS.GetUserDataDir(), $"Oasis_Clip_{DateTime.Now.Ticks}.mp4");
            
            GetNodeOrNull("/root/GodotScreenRecorder")?.Call("start_recording", _videoPath, 60);
            GD.Print($"[Recorder] 🔴 بدء تسجيل الشاشة بصيغة MP4 وبأداء الـ 60 FPS لتوثيق اللحظة الفانتازية.");
        }

        public void StopGameplayCaptureAndShare(string platform)
        {
            if (!_isRecording) return;
            _isRecording = false;
            GetNodeOrNull("/root/GodotScreenRecorder")?.Call("stop_recording");

            string msg = "شاهدوا مغامرتي الفريدة وحواراتي الخاصة مع الكائنات الناطقة في لعبة الواحة السحرية! #Project_OASIS";
            GetNodeOrNull("/root/GodotSharingPlugin")?.Call("share_video", _videoPath, platform, msg);
            
            EmitSignal("RecordingStopped", _videoPath);
        }
    }
}
