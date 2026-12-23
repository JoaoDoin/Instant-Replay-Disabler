<img src="assets/Replay.png" width="80" height="80" alt="">

# Instant Replay Disabler

Choose which games and apps NVIDIA Instant Replay should ignore. The utility saves exclusions in an NVIDIA driver profile, so you can close it after making changes.

<img src="assets/InstantReplayDisabler.png" width="800" alt="Instant Replay Disabler showing the Block app button, search field and three example exclusions with Remove buttons">

**Windows x64 · English · [MIT license](LICENSE)**

[Download the latest release](https://github.com/JoaoDoin/Instant-Replay-Disabler/releases/latest)

## Getting started

1. Download **InstantReplayDisabler.exe** from the release assets. Windows may warn you because the executable is unsigned.
2. Run the utility as administrator. It needs elevated access to update NVIDIA driver profiles.
3. Click **Block app**, select the game's or app's executable and confirm. If the app is running, restart it.
4. To undo a block, click **Remove** next to the executable and restart the affected app. Instant Replay must be enabled in the NVIDIA App for recording to resume.

**Rules match filenames.** Two copies of `game.exe` in different folders can both be affected. If the driver reports that an executable belongs to another profile, the utility leaves that profile intact and shows a warning.

## Requirements and limitations

- Windows 10 or 11 x64 with .NET Framework 4.8 or later in the 4.x series.
- A compatible NVIDIA GPU, a 64-bit driver with NVAPI, and Instant Replay in the NVIDIA App.
- NVIDIA Profile Inspector is optional.

The utility uses [NVIDIA's driver settings API](https://docs.nvidia.com/nvapi/group__drsapi.html) to associate executables with the shared `_DISABLE_INSTANT_REPLAY` profile. It sets DWORD `0x809D5F60` to `0x10000000`. The effect of this setting is undocumented and may vary by driver version. Test recording after each change. Other recording software can still capture the app.

**Before deleting this utility**, remove any blocks you want to undo. Exclusions stay in the driver after you delete the executable. A clean driver installation may erase them.

## Build on Windows

The application source and manifest live in [src](src/). The [assets](assets/) folder contains the Windows icon and README image. Run the icon generator in [tools](tools/) from the project root to regenerate both files. The [integration test](tests/Check.cs) uses a temporary NVIDIA driver session.

Download and extract the source code. Close any running copy of the utility in the project folder, then run this command from that folder in PowerShell or Command Prompt.

```powershell
.\build.cmd
```

The script uses the 64-bit .NET Framework C# compiler to create `InstantReplayDisabler.exe` in the project root. You can build without an NVIDIA GPU, Visual Studio or NuGet packages.

[GitHub Actions](.github/workflows/build.yml) builds on pushes, pull requests and manual runs. Open **Actions → Build Windows x64**, choose a successful run and download **InstantReplayDisabler-win-x64-unsigned**. The archive includes the unsigned executable, the license and `SHA256SUMS.txt`.

To verify a download, compare the following command's output with the hash in `SHA256SUMS.txt` from the same build.

```powershell
Get-FileHash .\InstantReplayDisabler.exe -Algorithm SHA256
```

## Privacy

<a id="privacidade"></a>

The utility sends no telemetry and uploads no files. It reads Windows installation records to find app icons and stores the paths of selected executables under `HKEY_CURRENT_USER\Software\InstantReplayDisabler\Executables`. Removing an exclusion leaves its cached path in the registry. The NVIDIA App and driver are separate products covered by [NVIDIA's privacy policy](https://www.nvidia.com/en-us/about-nvidia/privacy-policy/).

## Code signing policy

**Current builds are unsigned.** The project has applied to the [SignPath Foundation](https://signpath.org/) for code signing. Approval is pending.

[JoaoDoin](https://github.com/JoaoDoin) maintains the project, reviews external contributions and approves releases. The planned signing process requires a review of code and build changes, a GitHub Actions build from a reviewed tag and manual approval of each signing request.

See the [release guide](RELEASING.md) for publishing instructions.

## License

Released under the [MIT license](LICENSE). This independent project is not affiliated with NVIDIA.
