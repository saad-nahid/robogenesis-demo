# Download and open the Windows demonstration

**[Open the public v3 release and expand Assets](https://github.com/saad-nahid/robogenesis-demo/releases/tag/demo-2026.12.20-v3).** The repository's automatic Source code ZIP is documentation, not the application. The [instructional video](GUIDE.md) and software are available.

## Recommended: verified Windows setup helper

[Download RoboGenesis-Setup.exe](https://github.com/saad-nahid/robogenesis-demo/raw/refs/heads/main/Install/RoboGenesis-Setup.exe), choose a new local destination and click **Download and set up**. It handles both part downloads, verifies the pinned SHA256 hashes, joins the archive and extracts it. Then click **Open demo folder** and open **Open RoboGenesis.cmd** yourself.

No manual PowerShell command is needed for this path. Windows x64, .NET Framework 4.8, WebView2 and 10 GB free are required. The helper and app are unsigned: do not bypass Windows protections. [Source and verification](Install/README.md). Application release bytes are unchanged. The manual method below remains available.

## Manual method: prepare one download folder

Use Windows x64 with Microsoft WebView2. This is a portable application, not an installer. Keep about 10 GB free for the downloaded parts, assembled archive and extracted application. Further space is needed for your own saved work.

Create a new empty folder, for example `RoboGenesis-Demo-Download`. On the published release page, expand **Assets** and save these four files into that same folder:

- `RoboGenesis-Demo-Windows-x64-v3.zip.part01` — 1,800,000,000 bytes
- `RoboGenesis-Demo-Windows-x64-v3.zip.part02` — 854,375,215 bytes
- `Download-manifest.json`
- `Join-Demo.ps1`

`File-manifest.json` is an optional detailed file inventory. Do not rename the four required files. Wait for both large downloads to finish. Do not open an individual part as a ZIP.

## Verify, join and extract

Open the download folder in File Explorer. Right-click an empty area and choose **Open in Terminal**. In a PowerShell tab, enter:

```powershell
.\Join-Demo.ps1
```

The helper checks both part sizes and SHA256 checksums before writing the combined ZIP, then verifies the combined ZIP and extracts it. Leave the terminal open until it prints **Verified and extracted**. This can take time; a silent period is not a request to run the command again.

If your system prevents running the script, do not change security settings or execution policy to force it. Ask the publisher for a supported alternative delivery. If a part is missing, incomplete or has a checksum mismatch, download that named part again. If output already exists, use the completed extracted application or start with a fresh download folder; the helper refuses to overwrite existing output.

## Open the application

In File Explorer open these folders in order:

`Extracted-Demo` → `RoboGenesis-Demo`

Double-click **Open RoboGenesis.cmd**. Keep its `RoboGenesis` subfolder intact. No account sign-in or paid API key is required for the bundled local demonstration. The first local-model response can take longer than later responses. Do not disable Windows protections if your system blocks this unsigned prototype.

The first project is **RoboGenesis demonstration project**, with **synthetic-motion.csv**. The car is an original neutral educational model. All reported results are software simulations. Optional video-frame decoding and real hardware integration are not supplied.

The complete reconstructed archive is 2,654,375,215 bytes, SHA256:

```text
104b79672d2cfda228a3a40edff23ab7e840a18db15cfdab0fb272300fefcaa3
```

