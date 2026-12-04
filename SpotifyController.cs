using System;
using System.Linq;
using System.Threading.Tasks;
using System.Diagnostics;
using Windows.Media.Control;

namespace SpotOverlay;

internal sealed class SpotifyController
{
    private GlobalSystemMediaTransportControlsSessionManager?
        _manager;

    public async Task InitializeAsync()
    {
        _manager = await
            GlobalSystemMediaTransportControlsSessionManager
                .RequestAsync();
    }

    private GlobalSystemMediaTransportControlsSession?
        GetSpotifySession()
    {
        if (_manager == null)
            return null;

        return _manager
            .GetSessions()
            .FirstOrDefault(session =>
                session.SourceAppUserModelId.Contains(
                    "Spotify",
                    StringComparison.OrdinalIgnoreCase
                )
            );
    }

    public bool IsAvailable()
    {
        return GetSpotifySession() != null;
    }

    public bool IsPlaying()
    {
        try
        {
            var session = GetSpotifySession();

            return session?
                .GetPlaybackInfo()?
                .PlaybackStatus ==
                    GlobalSystemMediaTransportControlsSessionPlaybackStatus
                        .Playing;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.Message);
            return false;
        }
    }

    public async Task<bool> PreviousAsync()
    {
        try
        {
            var session = GetSpotifySession();

            return session != null &&
                await session.TrySkipPreviousAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.Message);
            return false;
        }
    }

    public async Task<bool> NextAsync()
    {
        try
        {
            var session = GetSpotifySession();

            return session != null &&
                await session.TrySkipNextAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.Message);
            return false;
        }
    }

    public async Task<bool> PlayPauseAsync()
    {
        try
        {
            var session = GetSpotifySession();

            return session != null &&
                await session.TryTogglePlayPauseAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.Message);
            return false;
        }
    }
}
