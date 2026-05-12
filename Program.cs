using NAudio.Wave; // dotnet add package NAudio

namespace TocarMusica;

public static class Program
{
    static AudioFileReader audioFile;
    
    static IWavePlayer outputDevice;
    
    static float volume = 0.1f;

    private static string _musicaAtual;

    private static Estado _estado = Estado.ListarMusicas;
    
    
    public static void Main(string[] args)
    {

        while (_estado != Estado.Sair)
        {
            switch (_estado)
            {
                case Estado.ListarMusicas:
                {
                    _musicaAtual = ListarMusicas();
                    break;
                }
                case Estado.TocarMusica:
                {
                    TocarMusica(_musicaAtual);
                    Player();
                    break;
                }

                case Estado.PararMusica:
                {
                    PararMusica();
                    break;
                }
            }
        }
    }


    private static string ListarMusicas()
    {
        var musicPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Musicas");

        List<string> musicas = [];
        
        while (true)
        {
            var counter = 1;
            foreach (var file in Directory.EnumerateFiles(musicPath, "*.mp3"))
            {
                
                Console.WriteLine($"[ {counter++} ]{Path.GetFileName(file)}");
                musicas.Add(file);
            }

            var opcao = LerInt("\nESCOLHA UMA DAS MUSICAS ACIMA\nSua escolha: ");
            if (opcao < 1 || opcao > musicas.Count)
            {
                musicas.Clear();
                Console.Clear();
                continue;
            }

            _estado = Estado.TocarMusica;
            return musicas[opcao - 1];
        }
    }


    private static void Player()
    {
        try
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine(
                    $"Pressione \"P\" para parar a música.\nPressione \"E\" para continuar a música.\nPressione \"R\" para reiniciar a música.\nPressione \"W\" para aumentar o volume.\nPressione \"X\" para sair do programa.\nPressione \"V\" para trocar a música.\n\nVolume: {audioFile.Volume:F2}\n");
                var key = Console.ReadKey();

                switch (key.Key)
                {
                    case ConsoleKey.X:
                        _estado = Estado.Sair;
                        return;
                    
                    case ConsoleKey.P:
                        outputDevice.Pause();
                        break;
                    
                    case ConsoleKey.E:
                        outputDevice.Play();
                        break;
                    
                    case ConsoleKey.R:
                        audioFile.Position = 0;
                        break;
                    
                    case ConsoleKey.W:
                        volume = Math.Clamp(volume + 0.05f, 0f, 1f);
                        audioFile.Volume = volume;
                        break;
                    
                    case ConsoleKey.S:
                        volume = Math.Clamp(volume - 0.05f, 0f, 1f);
                        audioFile.Volume = volume;
                        break;
                    
                    case ConsoleKey.V:
                        PararMusica();
                        _estado = Estado.ListarMusicas;
                        Console.Clear();
                        return;
                    
                    default:
                        continue;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERRO: {ex.Message}");
        }
        
    }


    private static void PararMusica()
    {
        outputDevice?.Stop();
        outputDevice?.Dispose();
        audioFile?.Dispose();
    }
    
    
    private static void TocarMusica(string musica)
    {
        try
        {
            outputDevice = new WaveOutEvent();
            audioFile = new AudioFileReader(musica)
            {
                Volume = volume
            };
            
            outputDevice.Init(audioFile);
            outputDevice.Play();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERRO: {ex.Message}");
        }
    }

    
    private static int LerInt(string msg)
    {
        try
        {
            while (true)
            {
                Console.Write(msg);
                if (int.TryParse(Console.ReadLine(), out var inteiro))
                {
                    return inteiro;
                }
            }
        }
        catch
        {
            return -1;
        }
    }
}