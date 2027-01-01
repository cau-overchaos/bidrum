using System;

namespace BidrumStar.Playing
{
    /// <summary>
    /// How to play a chart. The notes move by either <see cref="Speed"/> or <see cref="Bpm"/>, so exactly one of them
    /// is set.
    /// </summary>
    public class ChartPlaySettings
    {
        public const double DefaultSpeed = 2.5;
        public const double MinSpeed = 0.5;
        public const double MaxSpeed = 10;

        /// <summary>The BPM when it's turned on. A chart of 120 BPM looks the same as by default.</summary>
        public const int DefaultBpm = 300;
        public const int MinBpm = 50;
        public const int MaxBpm = 999;

        public const double DefaultRush = 1;
        public const double MinRush = 0.5;
        public const double MaxRush = 2;

        /// <summary>The notes move this many times as fast as the BPM of the chart. Null if the BPM is set.</summary>
        public double? Speed { get; private set; } = DefaultSpeed;

        /// <summary>The notes move as fast as this BPM at speed 1, in every chart. Null if the speed is set.</summary>
        public int? Bpm { get; private set; }

        /// <summary>The playback speed of the song.</summary>
        public double Rush { get; private set; } = DefaultRush;

        /// <summary>Whether to darken the background (BGA).</summary>
        public bool IsBgaDark { get; set; }

        /// <summary>Sets the speed and unsets the BPM.</summary>
        public void SetSpeed(double speed)
        {
            Speed = Math.Clamp(Math.Round(speed, 1), MinSpeed, MaxSpeed);
            Bpm = null;
        }

        /// <summary>Sets the BPM and unsets the speed.</summary>
        public void SetBpm(int bpm)
        {
            Bpm = Math.Clamp(bpm, MinBpm, MaxBpm);
            Speed = null;
        }

        public void SetRush(double rush)
        {
            Rush = Math.Clamp(Math.Round(rush, 1), MinRush, MaxRush);
        }
    }
}
