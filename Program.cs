using NAudio.Wave; // dotnet add package NAudio

namespace TocarMusica;

public static class Program
{
    private static AudioFileReader? _audioFile;
    
    private static IWavePlayer? _outputDevice;
    
    private static float _volume = 0.1f;

    private static string? _musicaAtual;

    private static Estado _estado = Estado.ListarMusicas;

    private static bool _paradoManualmente;
    
    private static readonly string MusicPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Musicas");
    
    public static void Main(string[] args)
    {

        while (true)
        {
            var resultado = MusicaExiste();

            if (resultado)
            {
                while (true)
                {
                    Console.WriteLine("A PASTA \"Musicas\" foi criada, adicione as musicas nela e depois aperte QUALQUER TECLA para continuar.");
                    Console.ReadKey();

                    Console.Clear();

                    if (!Directory.EnumerateFiles(MusicPath, "*.mp3").Any())
                    {
                        Console.WriteLine("Nenhuma música encontrada na pasta \"Musicas\".");
                        Console.WriteLine("Adicione arquivos .mp3 e pressione QUALQUER TECLA para continuar.");

                        Console.ReadKey();
                        Console.Clear();
                        continue;
                    }

                    break;
                }
            }
            
            if (_estado == Estado.Sair)
            {
                PararMusica();
                break;
            }
            
            switch (_estado)
            {
                case Estado.ListarMusicas:
                {
                    _musicaAtual = ListarMusicas();
                    break;
                }
                case Estado.TocarMusica:
                {
                    Console.Clear();
                    if (_musicaAtual != null)
                    {
                        TocarMusica(_musicaAtual);
                        Player();
                    }
                    break;
                }
            }
        }
    }


    private static string ListarMusicas()
    {
        List<string> musicas = [];
        
        while (true)
        {
            var counter = 1;

            musicas.Clear();

            Console.WriteLine("DIGITE 0 (ZERO) PARA SAIR.");
            
            foreach (var file in Directory.EnumerateFiles(MusicPath, "*.mp3"))
            {
                
                Console.WriteLine($"[ {counter++} ]{Path.GetFileName(file)}");
                musicas.Add(file);
            }

            var opcao = LerInt("\nESCOLHA UMA DAS MUSICAS ACIMA\nSua escolha: ");
            if (opcao == 0)
            {
                _estado = Estado.Sair;
                return null!;
            }
            if (opcao < 1 || opcao > musicas.Count)
            {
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
            DesenharPlayer();
            
            while (true)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey();

                    Console.Clear();
                    
                    switch (key.Key)
                    {
                        case ConsoleKey.X:
                            PararMusica();
                            _estado = Estado.Sair;
                            return;

                        case ConsoleKey.P:
                            _paradoManualmente = true;
                            _outputDevice?.Pause();
                            break;

                        case ConsoleKey.E:
                            _paradoManualmente = false;
                            _outputDevice?.Play();
                            break;

                        case ConsoleKey.R:
                            _audioFile?.Position = 0;
                            break;

                        case ConsoleKey.W:
                            _volume = Math.Clamp(_volume + 0.05f, 0f, 1f);
                            _audioFile?.Volume = _volume;
                            break;

                        case ConsoleKey.S:
                            _volume = Math.Clamp(_volume - 0.05f, 0f, 1f);
                            _audioFile?.Volume = _volume;
                            break;

                        case ConsoleKey.V:
                            PararMusica();
                            _estado = Estado.ListarMusicas;
                            Console.Clear();
                            return;

                        default:
                            continue;
                    }

                    DesenharPlayer();
                }

                Thread.Sleep(50);

                if (_paradoManualmente)
                {
                    continue;
                }
                if (_outputDevice?.PlaybackState != PlaybackState.Stopped)
                {
                    continue;
                }
                
                PararMusica();
                _estado = Estado.ListarMusicas;
                Console.Clear();
                return;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERRO: {ex.Message}");
        }
        
    }


    private static void PararMusica()
    {
        _outputDevice?.Stop();
        _outputDevice?.Dispose();
        _audioFile?.Dispose();
    }
    
    
    private static void TocarMusica(string musica)
    {
        _paradoManualmente = false;
        
        try
        {
            _outputDevice = new WaveOutEvent();
            _audioFile = new AudioFileReader(musica)
            {
                Volume = _volume
            };
            
            _outputDevice.Init(_audioFile);
            _outputDevice.Play();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERRO: {ex.Message}");
        }
    }


    private static void DesenharPlayer()
    {
        Console.Clear();

        Console.WriteLine($"""
Pressione "P" para parar a música.
Pressione "E" para continuar a música.
Pressione "R" para reiniciar a música.
Pressione "W" para aumentar o volume.
Pressione "S" para diminuir o volume.
Pressione "X" para sair do programa.
Pressione "V" para trocar a música.

Volume: {_audioFile?.Volume:F2} 
""");
    }
    
    
    private static bool MusicaExiste()
    {
        if (Directory.Exists(MusicPath))
        {
            return false;
        }

        Directory.CreateDirectory(MusicPath);
        return true;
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