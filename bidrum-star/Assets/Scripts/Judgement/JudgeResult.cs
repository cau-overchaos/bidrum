namespace BidrumStar.Judgement
{
    /// <summary>The result of a single tick.</summary>
    public readonly struct JudgeResult
    {
        /// <summary>
        /// The accuracy of the notes judged in this tick, or null if no note is judged.
        /// If multiple notes are judged, it's the worst accuracy.
        /// </summary>
        public HitAccuracy? Accuracy { get; }

        /// <summary>The combo after this tick. It becomes 0 when the combo breaks.</summary>
        public int CurrentCombo { get; }

        public int CurrentHealth { get; }

        public JudgeResult(HitAccuracy? accuracy, int currentCombo, int currentHealth)
        {
            Accuracy = accuracy;
            CurrentCombo = currentCombo;
            CurrentHealth = currentHealth;
        }
    }
}
