// DXR Cockpit Simulator — Phase 0 DXR Smart Infotainment Architectural Contracts
// Covers Now Playing, Lyrics, Music Library, Offline Metadata, and Native Android Audio Bridge.

using System;
using System.Collections.Generic;
using DXR.Core;

namespace DXR.Infotainment
{
    public enum InfotainmentScreen
    {
        NowPlaying,
        Lyrics,
        MusicLibrary
    }

    public enum RepeatMode
    {
        Off,
        RepeatAll,
        RepeatOne
    }

    public sealed class AudioTrackMetadata
    {
        public string ContentUri { get; set; }
        public string Title { get; set; }
        public string Artist { get; set; }
        public string Album { get; set; }
        public string ReleaseYear { get; set; }
        public string Genre { get; set; }
        public long DurationMs { get; set; }
        public byte[] EmbeddedArtworkBytes { get; set; }
        public string EmbeddedLyrics { get; set; }
    }

    public readonly struct SynchronizedLyricLine
    {
        public readonly long TimestampMs;
        public readonly string Text;

        public SynchronizedLyricLine(long timestampMs, string text)
        {
            TimestampMs = timestampMs;
            Text = text;
        }
    }

    public interface IAndroidAudioBridge
    {
        event Action<AudioTrackMetadata> OnTrackChanged;
        event Action<long, long> OnPlaybackProgress;
        event Action<bool> OnPlayingStateChanged;

        DxrResult<bool> OpenAudioFolderPicker();
        DxrResult<IReadOnlyList<AudioTrackMetadata>> QueryIndexedTracks();
        DxrResult<bool> PlayTrack(string contentUri);
        void TogglePlayPause();
        void NextTrack();
        void PreviousTrack();
        void SeekTo(long positionMs);
        void SetVolume(float normalizedVolume);
    }

    public interface ILyricsSyncService
    {
        IReadOnlyList<SynchronizedLyricLine> ActiveLines { get; }
        int ActiveLineIndex { get; }
        DxrResult<IReadOnlyList<SynchronizedLyricLine>> ParseLrcContent(string rawLrcText);
        int ResolveLineIndexAt(long playbackPositionMs);
    }

    public interface IInfotainmentController
    {
        InfotainmentScreen ActiveScreen { get; }
        bool IsShuffleEnabled { get; }
        RepeatMode RepeatMode { get; }
        void NavigateTo(InfotainmentScreen screen);
    }
}
