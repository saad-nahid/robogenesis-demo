# RoboGenesis AI — Windows demonstration edition

This demonstration edition is based on the latest implemented RoboGenesis platform release 4.12.1-rc.3+classic.3, packaged on 20 December 2026. It is an evaluation prototype, not the full development project or a finished production release.

## Start
Extract the complete package to a short local path on Windows x64. Open **Open RoboGenesis.cmd**. Keep RoboGenesis.exe, resources and Notices together. No username, password, cloud API key or developer environment is needed for the included local demonstration. Microsoft WebView2 must be installed. The package includes its Node runtime, local Qwen model, inference engine, isolated controller runtime and required licenses. It is unsigned. Do not disable system protections or bypass warnings; contact the publisher if Windows blocks opening it.

The first run creates a **RoboGenesis demonstration project** with three synthetic speed samples. It creates a separate local workspace under your Windows profile. It never imports the author's project database or credentials. Closing the app stops its local worker.

## What is included
- Actual RoboGenesis project workspace and runtime UI, not the separate browser-only neutral preview.
- Software track simulation with bend, stopping and crossing scenarios; configurable inputs and replay/comparison.
- Controller Studio and its isolated Python runtime.
- Evidence import, signal analysis, reports and persistent local project history.
- Bundled local Qwen inference. CPU response time depends on hardware. Paid cloud usage is disabled by the desktop worker.
- MCP runtime clients for optional external-host integration. Configuring an external host requires additional steps and fresh scoped credentials generated on the recipient's own computer.
- Original neutral educational robot mesh with wheel animation, and an original primitive workshop scene.

## What is excluded
The development repository and Git history, OPC submission PDFs, final competition film, social videos/poster, author workspaces/keys/profiles, sponsor meshes and resource packs, archived competition recordings and precomputed competition results are not included. Historical example-import routes are intentionally unavailable. Use the newly generated sample or import your own permitted data.

The bundled JavaScript/Python modules are necessary runtime implementation dependencies and are readable. This is not an encrypted source distribution or a release of every development source and asset.

The neutral car is not a sponsor model and its appearance does not identify a real physical robot. Simulation configurations are educational assumptions, not validated hardware dynamics. Existing internal KT-prefixed identifiers remain for compatibility and do not imply sponsor affiliation or authorization.

Physical robots, ROS/Gazebo installations, external storage/CI, paid providers and third-party MCP hosts are not preconfigured. Local tests do not establish real-world safety, teaching effectiveness, commercial results or universal computer compatibility.

## Privacy and security
The app and bundled model bind to loopback. Session credentials are generated locally. Do not copy your own workspace, model-key vault or generated MCP credentials into a public folder. The package contains no author API keys. A targeted credential-pattern scan is not a substitute for monitoring your own later configuration.

## Roadmap
Stability, usability, test coverage, hardware integrations and additional teaching workflows remain ongoing development priorities. Planned capabilities are not represented as already shipped or validated.

## Third-party notices
Read **RoboGenesis/Notices**. Qwen3-4B-Instruct-2507 is bundled as a Q4_K_M GGUF for local inference, under its included Apache-2.0 terms. Other runtimes, libraries and fonts retain their respective notices. RoboGenesis application rights remain with the project owner; distribution of this demo grants no ownership of the private development project.

Video frame decoding is intentionally excluded from this public edition. The optional video UI may still display file metadata; decoded frame analysis requires a separately licensed decoder distribution. No decoder is installed or downloaded automatically.
