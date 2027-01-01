namespace BidrumStar.Judgement
{
    /// <summary>The overall grade of a played chart, ordered from the best to the worst.</summary>
    public enum Rank
    {
        SSSPlus,
        SSS,
        SSPlus,
        SS,
        SPlus,
        S,
        APlus,
        A,
        B,
        C,
        D,
        E,

        /// <summary>The health reached 0, regardless of the score.</summary>
        F,
    }
}
