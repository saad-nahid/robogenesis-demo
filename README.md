<p align="center"><img src="assets/mark.svg" width="76" alt="RoboGenesis AI logo"></p>
<h1 align="center">RoboGenesis AI</h1>
<p align="center">A local engineering workspace for simulation, evidence and bounded AI workflows.</p>
<p align="center"><strong>Demonstration edition · Windows x64 · 20 December 2026</strong></p>

## Delivery status

The tested Windows demonstration software is available now. **[Download v3](https://github.com/saad-nahid/robogenesis-demo/releases/tag/demo-2026.12.20-v3)** · **[Step-by-step quick start](DOWNLOAD.md)**. [Watch the 4:24 guide](GUIDE.md). Use the named release assets, not the automatic **Source code** archive. This repository holds delivery documentation, not the private development history.

## Guided walkthrough

[![Watch the RoboGenesis walkthrough](Workshop-cover.jpg)](https://github.com/saad-nahid/robogenesis-demo/releases/download/demo-2026.12.20-v3/RoboGenesis-Quickstart-v3-1080p.mp4)

**[Watch/download 1080p](https://github.com/saad-nahid/robogenesis-demo/releases/download/demo-2026.12.20-v3/RoboGenesis-Quickstart-v3-1080p.mp4)** · [1440p HQ](https://github.com/saad-nahid/robogenesis-demo/releases/download/demo-2026.12.20-v3/RoboGenesis-Quickstart-v3-1440p.mp4) · [Written walkthrough and chapters](Quickstart.md)

4 min 24 s, English narration with Chinese subtitles. Covers download and launch, simulation, Python, local AI, comparison, scoped MCP and reopening saved work.

## What you can try

| Capability | Verified in this demonstration build |
|---|---|
| Desktop application | Native launch, rendering, save and reopen |
| Simulation | Bend, stopping and crossing calculations with an original neutral robot |
| Evidence | Import synthetic data and reopen saved case |
| Controller Studio | Editor navigation, isolated Python runtime and local export |
| Local AI workflow | Real bundled Qwen goal → bounded decisions → simulation → independent comparison/qualification → persistent result |
| Failure handling | Incompatible/regressing recipient rejection, explicit stop, stale-step rejection and required authorization |
| MCP | Bundled bridge initialization, five-tool discovery and a read-only scoped case query |

The local AI workflow was tested without paid cloud API keys. This does not claim n8n/Zapier integration, unrestricted automation or physical robot control. Results apply to software simulations. Read [the full capability and limitation notes](CAPABILITIES.md).

## Quick start

Follow the [step-by-step download and launch instructions](DOWNLOAD.md) for the exact filenames, terminal command and recovery steps.

1. Use the application release assets, not this repository's Source code ZIP.
2. Download both named `.part01` and `.part02` files, `Download-manifest.json` and `Join-Demo.ps1` into one fresh folder.
3. Run `Join-Demo.ps1` in an allowed PowerShell session. It verifies both parts, joins them, verifies the whole ZIP and extracts it. Do not weaken execution policy or security protections if your computer blocks a script; contact the publisher for an alternative private transfer of the single ZIP.
4. Open `Extracted-Demo/RoboGenesis-Demo/Open RoboGenesis.cmd`. Keep the application, resources and Notices together. No account, token entry or paid API key is needed for the bundled local demonstration.

Windows x64 and Microsoft WebView2 are required. This is an unsigned prototype. Do not disable Windows protections to launch it. External ROS/Gazebo services, hardware, cloud providers and third-party MCP hosts require separate setup and are not preconfigured.

## First engineering workflow

The first run creates **RoboGenesis demonstration project** containing **synthetic-motion.csv**. Explore the track simulator and controller editor, then open **Agent runs** and use the bundled model with this goal

> Run a full agent mission on the S-bend. Compare tracking errors and validate a better controller.

Approve only the software simulation scope. Review the model's choices and the independent results. The model does not score its own work or control hardware. Save, close and reopen to inspect the retained decision history.

## Scope and provenance

This demonstration is based on implemented platform release **4.12.1-rc.3+classic.3**, public snapshot **demo-2026.12.20-v3**. It is not the full project, every integration or a finished production release. Original primitive robot/workshop assets replace competition-specific meshes. Archived competition recordings, submission documents/film, private profiles, author credentials and development history are excluded. Runtime JavaScript/Python modules are included only as required to run the application and are readable.

The bundled model and runtime dependencies retain their licenses in **RoboGenesis/Notices**. Application rights remain with the project owner. No rights to private project materials or third-party sponsor resources are granted.

## Development continues

Future work prioritizes stability, usability, broader testing and technical extensions. Roadmap items are not represented as completed features or validated real-world results.

Optional video-frame decoding is not shipped in this snapshot; the interface explains this limitation. The original full platform remains private.




