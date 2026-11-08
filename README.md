# TocarMusica

Player de áudio para console, escrito em C# com .NET 10 e NAudio. O programa lista e reproduz arquivos MP3 locais e permite controlar a reprodução pelo teclado.

## Requisitos

- .NET 10 SDK para compilar e executar a partir do código-fonte.
- Windows x64 para a versão publicada pelo workflow do GitHub Actions.
- Arquivos de áudio no formato `.mp3`.

## Como executar

Na pasta do projeto, restaure as dependências e inicie o programa:

```bash
dotnet restore TocarMusica.sln
dotnet run --project TocarMusica.csproj
```

O programa procura músicas na pasta `Musicas`, localizada ao lado do executável. Ao executar com `dotnet run` em configuração Debug, por exemplo, o caminho normalmente será `bin/Debug/net10.0/Musicas/`.

Se a pasta ainda não existir, o programa a cria e aguarda que sejam adicionados arquivos MP3. Copie as músicas para essa pasta e pressione uma tecla para continuar. Se a pasta já existir, mas estiver vazia, escolha `0` para sair, adicione arquivos e execute novamente.

## Controles

Na lista, digite o número da música desejada. Digite `0` para sair. Durante a reprodução, use:

| Tecla | Ação |
| --- | --- |
| `P` | Pausar |
| `E` | Retomar |
| `R` | Reiniciar a música atual |
| `W` | Aumentar o volume em 5% |
| `S` | Diminuir o volume em 5% |
| `V` | Parar e voltar à lista de músicas |
| `X` | Parar e sair do programa |

O volume inicial é 10%. Os ajustes ficam limitados ao intervalo de 0% a 100% e são mantidos entre as músicas durante a execução. Quando uma faixa termina, o programa retorna à lista.

## Compilar e publicar

Para compilar em Release:

```bash
dotnet build TocarMusica.sln -c Release
```

O workflow manual `Build Release` publica uma versão autocontida para Windows x64 como executável único. Para gerar uma publicação local equivalente:

```bash
dotnet publish ./TocarMusica.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:PublishTrimmed=false -o publish
```

Coloque os arquivos MP3 na pasta `publish/Musicas`, ao lado de `TocarMusica.exe`. Se a pasta não existir, o próprio programa a cria na primeira execução.

## Estrutura do projeto

- `Program.cs`: criação da pasta de músicas, listagem, menu do console e reprodução/controles via NAudio.
- `Estado.cs`: enumeração dos estados de navegação do programa.
- `TocarMusica.csproj`: configuração do executável .NET 10 e dependência NAudio 2.3.0.
- `.github/workflows/release.yml`: workflow manual de publicação para Windows x64.
