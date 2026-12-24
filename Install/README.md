# Verified Windows setup helper

**[Download RoboGenesis-Setup.exe](https://github.com/saad-nahid/robogenesis-demo/raw/refs/heads/main/Install/RoboGenesis-Setup.exe)**, then open it if allowed by your system's normal security policy.

1. Choose a new folder on a local drive with at least **10 GB free**.
2. Click **Download and set up**. The helper downloads both existing public release parts, checks their pinned sizes and SHA256 hashes, joins and verifies the complete archive, then extracts it.
3. Click **Open demo folder**, then open **Open RoboGenesis.cmd** yourself. Setup never launches the application automatically.

This removes manual multi-file downloading and terminal assembly. It does **not** reduce the 2.65 GB download or silently install dependencies. Windows x64, .NET Framework 4.8 and Microsoft WebView2 are required. The helper and application are unsigned prototypes. Do not bypass Windows warnings, disable protections or change PowerShell execution policy. The [manual path](../DOWNLOAD.md) remains available.

No administrator access, registry changes, startup entries, account, payment, telemetry or cloud key is needed. The helper only accesses pinned GitHub HTTPS release endpoints. It does not inspect your projects or contact OPC. Existing destination folders are rejected; existing applications are not replaced. Completed verified downloads remain cached alongside your chosen destination for retry. Cancelling removes only this run's partial downloads/staging files; it retains completed downloads. An incomplete or invalid cached named part is rejected and must be replaced or downloaded into a fresh folder.

Release pinned by the helper: `demo-2026.12.20-v3`. Archive SHA256:

```text
104b79672d2cfda228a3a40edff23ab7e840a18db15cfdab0fb272300fefcaa3
```

The helper is a separate convenience tool; application release bytes are unchanged. [Source](Setup.cs), [build/test script](build.ps1), [test source](Setup.Tests.cs) and [verification receipt](VERIFICATION.json) are public. Hashes help detect changed files but do not replace a trusted digital signature.

To rebuild using the Windows .NET Framework compiler:

```powershell
.\Install\build.ps1
```

Do not weaken policy to run the build script; it is intended for an already permitted development environment. This compiles the helper, runs its path/hash/no-overwrite/cancellation tests and prints the binary hash. A rebuild can have a different executable hash because this older compiler embeds build metadata.

The local diagnostic mode `--verify-local PARTS_FOLDER NEW_DESTINATION` performs the same pinned verification/assembly/extraction on already downloaded parts without any download or application launch. The full-size archive was exercised this way and every extracted file was independently matched to the frozen v3 manifest. The entire internet download was not repeated in that test; release URLs and sizes were checked separately. No claim of broad external usability testing is made.
