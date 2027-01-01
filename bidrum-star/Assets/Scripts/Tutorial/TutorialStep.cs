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

        public string Message { get; private set; }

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
                CreateMessage("Welcome to Bidrum!\nLet's learn how to play the janggu.", 4000),
                CreateMessage("Hold the gungchae (round tip) in your left hand,\n" +
                              "and the yeolchae (thin stick) in your right hand.", 5000),
                CreateMessage("Notes come from both sides.\n" +
                              "Hit the drum when they reach the line next to the janggu.", 5000),

                CreateDemo("Orange note on the left:\nhit the left side with your left stick.",
                    leftStick, leftPane),
                CreatePractice("Your turn!\nLeft stick, left side", leftStick, leftPane),

                CreateDemo("Orange note on the right:\nhit the right side with your right stick.",
                    rightStick, rightPane),
                CreatePractice("Your turn!\nRight stick, right side", rightStick, rightPane),

                CreateDemo("Blue note on the right:\ncross over and hit it with your left stick.",
                    leftStick, rightPane),
                CreatePractice("Your turn!\nLeft stick, right side", leftStick, rightPane),

                CreateDemo("Blue note on the left:\ncross over and hit it with your right stick.",
                    rightStick, leftPane),
                CreatePractice("Your turn!\nRight stick, left side", rightStick, leftPane),

                CreateDemo("Long note:\nkeep the stick on the drum until the note ends.",
                    leftStick, leftPane, isHold: true),
                CreatePractice("Your turn!\nHit and hold with your left stick", leftStick, leftPane, isHold: true),

                CreateMessage("That's all!\nNow, let's play!", 3000),
            };
        }

        private static TutorialStep CreateMessage(string message, double duration)
        {
            return new TutorialStep
            {
                Message = message,
                Chart = new ChartData { Bpm = Bpm },
                Duration = duration,
            };
        }

        private static TutorialStep CreateDemo(string message, StickType stick, PaneType pane, bool isHold = false)
        {
            return CreateNotes(message, stick, pane, isHold, isHold ? 1 : 3, DemoEndDelay, isDemo: true);
        }

        private static TutorialStep CreatePractice(string message, StickType stick, PaneType pane, bool isHold = false)
        {
            return CreateNotes(message, stick, pane, isHold, isHold ? 2 : 3, PracticeEndDelay, isDemo: false);
        }

        private static TutorialStep CreateNotes(string message, StickType stick, PaneType pane, bool isHold,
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
                Message = message,
                Chart = chart,
                Duration = lastNoteEnd + endDelay,
                IsDemo = isDemo,
                Stick = stick,
            };
        }
    }
}
