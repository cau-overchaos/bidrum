using BidrumStar.Judgement;
using BidrumStar.Songs;

namespace BidrumStar
{
    /// <summary>A chart played until the end, and its result.</summary>
    public sealed class PlayedChart
    {
        public SongData Song { get; }
        public ChartData Chart { get; }
        public ChartGameResult Result { get; }

        public PlayedChart(SongData song, ChartData chart, ChartGameResult result)
        {
            Song = song;
            Chart = chart;
            Result = result;
        }
    }
}
