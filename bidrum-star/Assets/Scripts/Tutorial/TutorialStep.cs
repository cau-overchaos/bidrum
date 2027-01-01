using System.Collections.Generic;
using BidrumStar.Songs;

namespace BidrumStar.Tutorial
{
    /// <summary>
    /// A part of the tutorial: a message, and optionally notes to show along with it. Edit <see cref="CreateAll"/> to
    /// change the tutorial.
    /// </summary>
    public sealed class TutorialStep
    {
        // Times in milliseconds
        private const double Bpm = 120;
        private const double FirstNoteTiming = 2000;
        private const double NoteInterval = 1000;
        private const double HoldInterval = 2500;
        private const int HoldDuration = 1500;
        private const double DemoEndDelay = 1000;
        private const double PracticeEndDelay = 1500; // A note is judged as a miss 600 ms after its timing

        /// <summary>The key of the message, for <see cref="Texts.Get"/>.</summary>
        public string MessageKey { get; private set; }

        /// <summary>The notes to display. It has no notes if there's only a message.</summary>
        public ChartData Chart { get; private set; }

        /// <summary>How long the step is, in milliseconds.</summary>
        public double Duration { get; private set; }

        /// <summary>Whether the notes are hit automatically, instead of by the player.</summary>
        public bool IsDemo { get; private set; }

        /// <summary>The stick to explain, or null if it's about both.</summary>
        public StickType? Stick { get; private set; }

        public static List<TutorialStep> CreateAll()
        {
            const StickType leftStick = StickType.LeftStick;
            const StickType rightStick = StickType.RightStick;
            const PaneType leftPane = PaneType.LeftPane;
            const PaneType rightPane = PaneType.RightPane;

            return new List<TutorialStep>
            {
                CreateMessage("tutorial.welcome", 4000),
                CreateMessage("tutorial.sticks", 5000),
                CreateMessage("tutorial.timing", 5000),

                CreateDemo("tutorial.left-stick-left-pane.demo", leftStick, leftPane),
                CreatePractice("tutorial.left-stick-left-pane.practice", leftStick, leftPane),

                CreateDemo("tutorial.right-stick-right-pane.demo", rightStick, rightPane),
                CreatePractice("tutorial.right-stick-right-pane.practice", rightStick, rightPane),

                CreateDemo("tutorial.left-stick-right-pane.demo", leftStick, rightPane),
                CreatePractice("tutorial.left-stick-right-pane.practice", leftStick, rightPane),

                CreateDemo("tutorial.right-stick-left-pane.demo", rightStick, leftPane),
                CreatePractice("tutorial.right-stick-left-pane.practice", rightStick, leftPane),

                CreateDemo("tutorial.hold.demo", leftStick, leftPane, isHold: true),
                CreatePractice("tutorial.hold.practice", leftStick, leftPane, isHold: true),

                CreateMessage("tutorial.ending", 3000),
            };
        }

        private static TutorialStep CreateMessage(string messageKey, double duration)
        {
            return new TutorialStep
            {
                MessageKey = messageKey,
                Chart = new ChartData { Bpm = Bpm },
                Duration = duration,
            };
        }

        private static TutorialStep CreateDemo(string messageKey, StickType stick, PaneType pane, bool isHold = false)
        {
            return CreateNotes(messageKey, stick, pane, isHold, isHold ? 1 : 3, DemoEndDelay, isDemo: true);
        }

        private static TutorialStep CreatePractice(string messageKey, StickType stick, PaneType pane,
            bool isHold = false)
        {
            return CreateNotes(messageKey, stick, pane, isHold, isHold ? 2 : 3, PracticeEndDelay, isDemo: false);
        }

        private static TutorialStep CreateNotes(string messageKey, StickType stick, PaneType pane, bool isHold,
            int noteCount, double endDelay, bool isDemo)
        {
            var chart = new ChartData { Bpm = Bpm };
            var interval = isHold ? HoldInterval : NoteInterval;
            for (var i = 0; i < noteCount; i++)
            {
                chart.Chunks.Add(new ChunkData
                {
                    Type = ChunkType.Note,
                    Timing = FirstNoteTiming + i * interval,
                    Note = new NoteData
                    {
                        StickType = stick,
                        PaneType = pane,
                        Duration = isHold ? HoldDuration : null,
                    },
                });
            }

            var lastNoteEnd = FirstNoteTiming + (noteCount - 1) * interval + (isHold ? HoldDuration : 0);
            return new TutorialStep
            {
                MessageKey = messageKey,
                Chart = chart,
                Duration = lastNoteEnd + endDelay,
                IsDemo = isDemo,
                Stick = stick,
            };
        }
    }
}
