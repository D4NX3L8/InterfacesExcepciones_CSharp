# EV09 — Interfaces y manejo de excepciones en C#

Actividad **220501097-04-AA1 – EV09 – Aplicación de la programación orientada a objetos en C#:
Interfaces y manejo de excepciones**.

Solución con **un proyecto de consola por reto**:

| Proyecto | Reto | Contenido principal |
|---|---|---|
| `RetoInterfaces` | Reproductor de música | Interfaz `IMediaPlayer`, clase `MusicPlayer`, método `LoadTrack` |
| `RetoExcepciones` | Validación de edad | Excepción personalizada `EdadInvalidaException`, `try/catch/finally` |

## Requisitos

- SDK de .NET instalado (en este entorno: .NET 10.0.401).
- Visual Studio Code o Visual Studio.
- Terminal / consola de comandos.

Verificar con:

```bash
dotnet --version
dotnet --list-sdks
```

## Estructura

```text
InterfacesExcepciones_CSharp/
├── InterfacesExcepciones_CSharp.slnx
├── README.md
├── RetoExcepciones/
│   ├── EdadInvalidaException.cs
│   ├── Program.cs
│   └── RetoExcepciones.csproj
└── RetoInterfaces/
    ├── IMediaPlayer.cs
    ├── MusicPlayer.cs
    ├── Program.cs
    └── RetoInterfaces.csproj
```

## Cómo compilar y ejecutar

Desde la carpeta `InterfacesExcepciones_CSharp`:

```bash
# Compilar toda la solución
dotnet build InterfacesExcepciones_CSharp.slnx

# Ejecutar el reto de interfaces
dotnet run --project RetoInterfaces/RetoInterfaces.csproj

# Ejecutar el reto de excepciones (pide la edad por consola)
dotnet run --project RetoExcepciones/RetoExcepciones.csproj
```

## Reto 1 — Interfaces: `IMediaPlayer`

La interfaz define el contrato:

```csharp
public interface IMediaPlayer
{
    void Play();
    void Pause();
    void Stop();
    string GetCurrentTrack();
}
```

`MusicPlayer` implementa los cuatro métodos, mantiene el campo privado
`current_track` inicializado en `"Sin pista"` y agrega
`LoadTrack(string track_name)`.

Mensajes exactos exigidos por el enunciado:

| Método | Salida / comportamiento |
|---|---|
| `LoadTrack(track_name)` | `Pista cargada: <pista>` y actualiza `current_track` |
| `Play()` | `Reproduciendo: <pista actual>` |
| `Pause()` | `Pista en pausa` |
| `Stop()` | `Reproducción detenida` y deja `current_track` en `"Sin pista"` |
| `GetCurrentTrack()` | Devuelve el valor de `current_track` |

### Salida obtenida

![alt text](image.png)

## Reto 2 — Excepciones: validación de edad

`EdadInvalidaException` hereda de `Exception`. El programa lee la edad, usa
`int.Parse` para provocar `FormatException` cuando la entrada no es numérica,
lanza `EdadInvalidaException` si el valor queda fuera de `0 - 120`, y siempre
ejecuta el bloque `finally`.

| Caso de prueba | Entrada | Salida esperada |
|---|---|---|
| Edad válida | `25` | `Edad válida: 25 años` |
| No numérico | `abc` | `Error: Debes introducir un número válido` |
| Fuera de rango | `150` | `La edad debe estar entre 0 y 120 años` |
| Todos | cualquiera | `Proceso de validación finalizado` (bloque `finally`) |

### Salidas obtenidas

![alt text](image-1.png)

