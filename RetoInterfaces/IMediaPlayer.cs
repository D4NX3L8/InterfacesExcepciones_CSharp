namespace RetoInterfaces;

/// <summary>
/// Contrato que define las operaciones básicas de un reproductor de música.
/// </summary>
public interface IMediaPlayer
{
    void Play();

    void Pause();

    void Stop();

    string GetCurrentTrack();
}
