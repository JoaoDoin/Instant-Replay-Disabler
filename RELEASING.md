# Publicar uma versão

## Primeira publicação no GitHub

Crie um repositório público vazio, sem gerar outro README ou licença. Com o Git instalado, abra a pasta que contém este arquivo e execute:

```powershell
git init -b main
git add .
git status --short
```

Confira a lista antes do commit. Inclua a pasta oculta `.github` e os arquivos `.gitignore` e `.gitattributes`. Não inclua executáveis, backups, arquivos ZIP, certificados ou credenciais. Substitua SEU-USUARIO pelo nome da conta ou organização e ajuste o nome do repositório se necessário.

```powershell
git commit -m "Preparar Instant Replay Disabler para Windows x64"
git remote add origin https://github.com/SEU-USUARIO/Instant-Replay-Disabler.git
git push -u origin main
```

## Gerar a versão inicial sem assinatura

1. Revise o código, o manifesto, o ícone, o script de compilação e o workflow. Confira a versão em `AssemblyInfo.cs`. O projeto começa em `0.1.0`.
2. Aguarde a compilação de `main`. Confira o resultado em **Actions → Build Windows x64**. No commit revisado, execute `git tag v0.1.0` e `git push origin v0.1.0`. Aguarde a compilação da tag.
3. Baixe o artefato **InstantReplayDisabler-win-x64-unsigned** da tag. Confira o SHA-256 e teste o bloqueio e a remoção com um aplicativo de teste em um PC com NVIDIA. Reinicie o aplicativo após cada operação, verifique o resultado da gravação e confira se as demais entradas foram preservadas.
4. Em **Releases**, escolha a tag existente e anexe o ZIP do artefato. Informe os requisitos, o estado da assinatura e o resultado dos testes. Para a primeira versão, marque como pré-lançamento até validar a compatibilidade.
5. Nas notas, inclua um link com o título **Code signing policy**. Copie o endereço da seção correspondente no README público da tag. Não apresente a versão como assinada.

## Solicitar a SignPath Foundation

- Confira os [termos vigentes](https://signpath.org/terms). Mantenha o projeto público, ativo, documentado e com uma versão já publicada. O aceite depende da avaliação da fundação.
- Identifique na política do README as contas ou equipes que realmente mantêm, revisam e aprovam o projeto. Confira as declarações de privacidade e os requisitos de acesso e revisão antes de [solicitar a inscrição](https://signpath.org/apply).
- Após a aprovação, siga a [documentação da SignPath](https://signpath.io/documentation/) para vincular o repositório e configurar a origem confiável. Restrinja o artefato ao executável do produto **Instant Replay Disabler** e valide sua versão. Configure os responsáveis por aprovar cada assinatura.
- Adicione a etapa de assinatura somente para versões revisadas. Use o ID do artefato da etapa `artifact` do workflow. Mantenha credenciais em segredos de um ambiente protegido do GitHub e fora de builds de pull requests. O workflow atual não solicita assinaturas nem publica releases.
- Quando o serviço estiver ativo, atualize o README e as páginas de download com a atribuição exigida pela fundação e a política de assinatura efetiva. Diferencie versões assinadas das anteriores.
- Confira o arquivo devolvido com `Get-AuthenticodeSignature .\InstantReplayDisabler.exe`. Verifique o status, o signatário e o carimbo de tempo. Gere um novo SHA-256 **após** a assinatura, pois o arquivo terá mudado. Distribua o binário assinado acompanhado da licença e do novo hash.
