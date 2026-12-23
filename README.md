<img src="Replay.png" width="80" height="80" alt="">

# Instant Replay Disabler

Escolha quais jogos e aplicativos o Instant Replay da NVIDIA deve ignorar. O programa edita um perfil do driver e pode ser fechado depois que você salvar a alteração.

**Windows x64 · Interface em português · [Licença MIT](LICENSE)**

## Como usar

1. Na seção **Releases** do repositório, escolha uma versão publicada e baixe o pacote para Windows x64. Se ainda não houver uma versão, siga as instruções de compilação abaixo.
2. Extraia o pacote e abra `InstantReplayDisabler.exe`. O Windows pede permissão de administrador para que o programa possa alterar os perfis do driver.
3. Clique em **Bloquear aplicativo**, selecione o arquivo `.exe` do jogo ou aplicativo e confirme. Se o programa estiver aberto, reinicie-o.
4. Para desfazer o bloqueio, clique em **Remover** ao lado do executável e reinicie o aplicativo afetado. Para gravar, o Instant Replay também precisa estar ativado no NVIDIA App.

A regra vale pelo **nome do executável**. Duas cópias de `jogo.exe` em pastas diferentes podem ser afetadas pela mesma regra. Se o driver identificar que um executável já pertence a outro perfil, o app preserva esse vínculo e avisa sobre o conflito.

## Requisitos e limites

- Windows 10 ou 11 x64 com .NET Framework 4.8 ou posterior da linha 4.x.
- GPU NVIDIA compatível, driver com NVAPI de 64 bits e NVIDIA App com Instant Replay.
- Não é necessário instalar o NVIDIA Profile Inspector.

O app usa a [API de perfis do driver NVIDIA](https://docs.nvidia.com/nvapi/group__drsapi.html) para associar os executáveis ao perfil compartilhado `_DISABLE_INSTANT_REPLAY`. A opção DWORD `0x809D5F60` recebe o valor `0x10000000`. O efeito dessa opção é um comportamento não documentado e pode variar conforme o driver. Teste o resultado antes de confiar no bloqueio. Ele não impede a gravação por outros programas.

**Antes de excluir o utilitário**, remova os bloqueios que quiser desfazer. A lista fica no driver e sobrevive à exclusão do executável. Uma instalação limpa do driver pode apagá-la.

## Compilar no Windows

Baixe o código-fonte, extraia os arquivos e execute na pasta do projeto, pelo PowerShell ou Prompt de Comando:

```powershell
.\build.cmd
```

O script chama o compilador C# do .NET Framework de 64 bits e gera `InstantReplayDisabler.exe` na raiz. Feche a cópia anterior antes de recompilar. A compilação não exige GPU NVIDIA, Visual Studio nem pacotes NuGet.

O [GitHub Actions](.github/workflows/build.yml) compila em cada push, pull request e execução manual. Em **Actions → Build Windows x64**, abra uma execução concluída e baixe o artefato **InstantReplayDisabler-win-x64-unsigned**. Ele contém o executável sem assinatura, a licença e o arquivo `SHA256SUMS.txt`. Para conferir o hash após extrair o pacote, compare o resultado abaixo com o valor nesse arquivo.

```powershell
Get-FileHash .\InstantReplayDisabler.exe -Algorithm SHA256
```

## Privacidade

O aplicativo não envia telemetria nem faz uploads. Ele consulta as pastas de instalação registradas no Windows e guarda os caminhos dos executáveis selecionados em `HKEY_CURRENT_USER\Software\InstantReplayDisabler\Executables` para localizar os ícones. Remover um bloqueio não apaga esse histórico de caminhos. O NVIDIA App e o driver são produtos separados, sujeitos à [política de privacidade da NVIDIA](https://www.nvidia.com/en-us/about-nvidia/privacy-policy/).

## Code signing policy

**Os builds atuais não têm assinatura digital.** A integração com a [SignPath Foundation](https://signpath.org/) está planejada e depende de aprovação. O proprietário do repositório é o responsável pela manutenção, pela revisão de contribuições externas e pela aprovação das versões. A política prevista exige revisão das alterações no código e na automação, compilação a partir de uma tag revisada no GitHub Actions e aprovação manual de cada solicitação de assinatura.

Consulte o [guia de publicação](RELEASING.md) para preparar uma versão.

## Licença

Distribuído sob a [licença MIT](LICENSE). Projeto independente, sem afiliação à NVIDIA.
