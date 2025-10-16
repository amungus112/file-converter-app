# Bundled FFmpeg assets

This repository includes a lightweight FFmpeg stub (`ffmpeg`) that is used during
unit tests to simulate conversions without requiring the official binary. The
stub mirrors the invocation style used by the FFmpeg.NET integration and simply
copies the input file to the destination path.

For real-world scenarios (or when running on Windows), replace the stub with the
official FFmpeg binaries. The `win-x64` directory is intentionally left as a
placeholder to host `ffmpeg.exe`/`ffprobe.exe` when running conversions on
Windows offline.
