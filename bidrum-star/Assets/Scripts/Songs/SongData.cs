using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using UnityEngine;

namespace BidrumStar.Songs
{
    [Serializable]
    public class SongData
    {
        /// <summary>The folder name of the song, or null if it isn't loaded from a folder.</summary>
        [JsonIgnore]
        public string Id;

        [JsonProperty("title", Required = Required.Always)]
        public string Title;

        [JsonProperty("artist", Required = Required.Always)]
        public string Artist;

        /// <summary>
        /// The path of the cover image, or null if there's none.
        /// It's either an absolute path or a path relative to the StreamingAssets folder.
        /// </summary>
        [JsonProperty("coverImage")]
        public string CoverImage;

        [JsonIgnore]
        public string CoverImageUrl => GetUrl(CoverImage);

        /// <summary>
        /// The path of the music (ogg, mp3 or wav), or null if there's none.
        /// It's either an absolute path or a path relative to the StreamingAssets folder.
        /// </summary>
        [JsonProperty("music")]
        public string Music;

        [JsonIgnore]
        public string MusicUrl => GetUrl(Music);

        /// <summary>
        /// The path of the background video, or null if there's none.
        /// It's either an absolute path or a path relative to the StreamingAssets folder.
        /// </summary>
        [JsonProperty("backgroundVideo")]
        public string BackgroundVideo;

        [JsonIgnore]
        public string BackgroundVideoUrl => GetUrl(BackgroundVideo);

        [JsonProperty("charts", Required = Required.Always)]
        public List<ChartData> Charts = new();

        private static string GetUrl(string path)
        {
            return string.IsNullOrEmpty(path)
                ? null
                : Path.Combine(Application.streamingAssetsPath, path); // An absolute path is kept as it is
        }
    }

    [Serializable]
    public class ChartData
    {
        [JsonProperty("artist", Required = Required.Always)]
        public string Artist;

        [JsonProperty("level", Required = Required.Always)]
        public int Level;

        [JsonProperty("bpm", Required = Required.Always)]
        public double Bpm;

        [JsonProperty("levelCategory", Required = Required.Always)]
        public LevelCategory LevelCategory;

        [JsonProperty("chunks", Required = Required.Always)]
        public List<ChunkData> Chunks = new();
    }

    /// <summary>
    /// <see cref="Type"/> tells which payload property is used.
    /// To add a chunk type, add a <see cref="ChunkType"/> value and a nullable payload property here.
    /// </summary>
    [Serializable]
    public class ChunkData
    {
        [JsonProperty("type", Required = Required.Always)]
        public ChunkType Type;

        /// <summary>Timing in milliseconds.</summary>
        [JsonProperty("timing")]
        public double? Timing;

        [JsonProperty("note")]
        public NoteData Note;
    }

    [Serializable]
    public class NoteData
    {
        [JsonProperty("stickType", Required = Required.Always)]
        public StickType StickType;

        [JsonProperty("paneType", Required = Required.Always)]
        public PaneType PaneType;

        /// <summary>Hold duration in milliseconds. Null means a normal note, otherwise a hold note.</summary>
        [JsonProperty("duration")]
        public int? Duration;

        /// <summary>
        /// The combo increases every this many beats while a hold note is held. It's ignored for a normal note.
        /// </summary>
        [JsonProperty("beatPerCombo", NullValueHandling = NullValueHandling.Ignore)]
        public double BeatPerCombo = 16;
    }

    public enum LevelCategory
    {
        [EnumMember(Value = "EASY")] Easy,
        [EnumMember(Value = "NORMAL")] Normal,
        [EnumMember(Value = "HARD")] Hard,
        [EnumMember(Value = "VERY_HARD")] VeryHard,
    }

    public enum ChunkType
    {
        [EnumMember(Value = "note")] Note,
    }

    public enum StickType
    {
        LeftStick,
        RightStick,
    }

    /// <summary>The side of the drum that a stick hits.</summary>
    public enum PaneType
    {
        LeftPane,
        RightPane,
    }
}
