using System.Text;
using RetoInterfaces;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("=== Reto interfaces: IMediaPlayer ===");
Console.WriteLine();

MusicPlayer player = new MusicPlayer();

// La interfaz se usa como contrato: el programa conoce solo los métodos definidos en IMediaPlayer.
IMediaPlayer reproductor = player;

Console.WriteLine($"Pista inicial: {reproductor.GetCurrentTrack()}");
Console.WriteLine();

Console.WriteLine("--- Caso 1: cargar, reproducir y pausar ---");
player.LoadTrack("Bohemian Rhapsody - Queen");
reproductor.Play();
reproductor.Pause();
Console.WriteLine($"Pista actual: {reproductor.GetCurrentTrack()}");
Console.WriteLine();

Console.WriteLine("--- Caso 2: cambiar de pista, reproducir y detener ---");
player.LoadTrack("Imagine - John Lennon");
reproductor.Play();
reproductor.Stop();
Console.WriteLine($"Pista después de Stop(): {reproductor.GetCurrentTrack()}");
Console.WriteLine();

Console.WriteLine("Fin de la demostración.");
