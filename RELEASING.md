# Release guide

## Prepare a release

1. Review the source code, application manifest, icons, build script and [GitHub Actions workflow](.github/workflows/build.yml).
2. Update the assembly, file and product versions in [src/AssemblyInfo.cs](src/AssemblyInfo.cs). Use the same version for the release tag, prefixed with `v`.
3. Run `build.cmd` on Windows. On a compatible NVIDIA PC, test blocking and removing a test app. Restart the affected app after each change, verify recording behavior and confirm that other exclusions remain intact.
4. Push the reviewed changes to `main`. Wait for [Build Windows x64](https://github.com/JoaoDoin/Instant-Replay-Disabler/actions) to succeed. Confirm the commit matches the one you intend to tag.

## Publish an unsigned release

1. Download the **InstantReplayDisabler-win-x64-unsigned** artifact from the reviewed commit or its tag. Extract it and compare the result of `Get-FileHash .\InstantReplayDisabler.exe -Algorithm SHA256` with `SHA256SUMS.txt`.
2. In GitHub Releases, create or select the version tag on that exact commit. Attach `InstantReplayDisabler.exe` and its matching `SHA256SUMS.txt`. The binary contains the MIT license as an embedded resource.
3. Summarize changes, requirements, limitations and testing. State that the binary is unsigned and link to the [Code signing policy](https://github.com/JoaoDoin/Instant-Replay-Disabler#code-signing-policy). Use a pre-release for builds intended for testing.
4. Verify the public download links and the SHA-256 digest after publication. Keep older release assets unchanged.

## SignPath Foundation

The project has applied to the [SignPath Foundation](https://signpath.org/). The current workflow builds unsigned artifacts only. It does not submit signing requests or publish releases.

After approval, review the [program terms](https://signpath.org/terms) and [SignPath documentation](https://signpath.io/documentation/).

- Connect the repository as a trusted build source. Restrict artifacts to the Instant Replay Disabler executable and enforce product name and version metadata.
- Submit signing requests only for reviewed release tags. Use the artifact ID from the workflow's `artifact` step. Keep credentials in a protected GitHub environment and out of pull request builds. Require manual approval for each signing request.
- Update the README and download pages with the required attribution, team roles and active signing policy. Clearly identify which versions are signed.
- Check the signed file with `Get-AuthenticodeSignature .\InstantReplayDisabler.exe`. Verify the status, signer and timestamp. Generate a fresh SHA-256 checksum after signing, then publish the signed binary with its license and matching checksum.
