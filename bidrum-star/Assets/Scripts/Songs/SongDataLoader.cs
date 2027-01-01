using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace BidrumStar.Songs
{
    /// <summary>
    /// Loads the songs in <see cref="SongsDirectory"/>. Each song is a folder with a <c>song.json</c> file.
    /// The paths in the file are relative to the folder of the song.
    /// </summary>
    public static class SongDataLoader
    {
        private const string SongFileName = "song.json";

        /// <summary><c>$HOME/bidrum-star/songs</c></summary>
        public static string SongsDirectory => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "bidrum-star", "songs");

        /// <summary>
        /// Loads all songs, sorted by the folder name. A song which can't be loaded is skipped with an error log.
        /// </summary>
        public static List<SongData> LoadAll()
        {
            var songs = new List<SongData>();
            if (!Directory.Exists(SongsDirectory))
            {
                Debug.LogWarning($"There's no songs directory: {SongsDirectory}");
                return songs;
            }

            foreach (var directory in Directory.GetDirectories(SongsDirectory).OrderBy(x => x, StringComparer.Ordinal))
            {
                if (!File.Exists(Path.Combine(directory, SongFileName)))
                {
                    continue;
                }

                try
                {
                    songs.Add(Load(directory));
                }
                catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException)
                {
                    Debug.LogError($"Failed to load the song: {directory}\n{e.Message}");
                }
            }

            return songs;
        }

        /// <param name="songId">The <see cref="SongData.Id"/> of the song.</param>
        /// <inheritdoc cref="Load"/>
        public static SongData LoadById(string songId)
        {
            return Load(Path.Combine(SongsDirectory, songId));
        }

        /// <param name="directory">The folder of the song.</param>
        /// <exception cref="JsonException">The JSON is malformed or doesn't match the song schema.</exception>
        /// <exception cref="IOException">The file can't be read.</exception>
        public static SongData Load(string directory)
        {
            var song = SongJsonParser.Parse(File.ReadAllText(Path.Combine(directory, SongFileName)));
            song.Id = new DirectoryInfo(directory).Name;
            song.CoverImage = GetAbsolutePath(directory, song.CoverImage);
            song.Music = GetAbsolutePath(directory, song.Music);
            song.BackgroundVideo = GetAbsolutePath(directory, song.BackgroundVideo);
            return song;
        }

        private static string GetAbsolutePath(string directory, string path)
        {
            return string.IsNullOrEmpty(path) ? null : Path.GetFullPath(Path.Combine(directory, path));
        }
    }
}
