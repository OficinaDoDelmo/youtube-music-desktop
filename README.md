# YouTube Music Desktop

Um aplicativo de desktop para Windows que abre o YouTube Music em uma janela própria usando WebView2. A interface, a conta, a biblioteca e a reprodução vêm do serviço oficial em `music.youtube.com`; este projeto fornece o app e mantém os dados do navegador no perfil local do usuário.

## Requisitos

- Windows 10 ou 11 x64
- Microsoft Edge WebView2 Runtime (normalmente já vem instalado no Windows)
- .NET 8 SDK para compilar pelo terminal

## Executar e compilar

```powershell
dotnet run --project YoutubeMusicDesktop/YoutubeMusicDesktop.csproj
dotnet publish YoutubeMusicDesktop/YoutubeMusicDesktop.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o dist
```

O executável publicado pode ser fixado na barra de tarefas ou usado para criar um atalho de desktop. O perfil do app fica em `%LOCALAPPDATA%\YouTubeMusicDesktop\WebView2`, separado do navegador.

## Limites

Este é um cliente desktop que incorpora o site oficial; não implementa um serviço de música independente nem contorna autenticação, anúncios ou regras do YouTube. Login e disponibilidade de recursos dependem do Google/YouTube e do WebView2 Runtime instalado.

YouTube e YouTube Music são marcas do Google LLC. Este projeto não é afiliado ao Google.
