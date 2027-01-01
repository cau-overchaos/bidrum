namespace BidrumStar.Judgement
{
    public class ChartGameResult
    {
        public int PPPPerfectCount { get; internal set; }
        public int PerfectCount { get; internal set; }
        public int GreatCount { get; internal set; }
        public int GoodCount { get; internal set; }
        public int BadCount { get; internal set; }
        public int MissCount { get; internal set; }

        /// <summary>The current combo.</summary>
        public int Combo { get; internal set; }
        public int MaxCombo { get; internal set; }
        public long Score { get; internal set; }
        public int Health { get; internal set; }
        public int MaxHealth { get; internal set; }

        public int TotalJudgedNoteCount =>
            PPPPerfectCount + PerfectCount + GreatCount + GoodCount + BadCount + MissCount;
    }
}
