#!/usr/bin/env bash
set -euo pipefail

CONFIGURATION=${1:-Release}
RUNTIME_IDENTIFIER=${2:-win-x64}

REPO_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
ARTIFACTS_ROOT="${REPO_ROOT}/artifacts"
PUBLISH_ROOT="${ARTIFACTS_ROOT}/publish-${RUNTIME_IDENTIFIER}"
ZIP_PATH="${ARTIFACTS_ROOT}/FileConverter.zip"
FFMPEG_TARGET="${REPO_ROOT}/src/FileConverter/Assets/ffmpeg/win-x64/ffmpeg.exe"

mkdir -p "${ARTIFACTS_ROOT}"
FFMPEG_CACHE="${ARTIFACTS_ROOT}/ffmpeg-release-essentials.zip"
FFMPEG_EXTRACT_ROOT="${ARTIFACTS_ROOT}/ffmpeg-cache"

if [[ ! -f "${FFMPEG_CACHE}" ]]; then
  echo "Downloading FFmpeg binaries..."
  curl -L "https://www.gyan.dev/ffmpeg/builds/ffmpeg-release-essentials.zip" -o "${FFMPEG_CACHE}"
fi

rm -rf "${FFMPEG_EXTRACT_ROOT}"
mkdir -p "${FFMPEG_EXTRACT_ROOT}"
unzip -qo "${FFMPEG_CACHE}" -d "${FFMPEG_EXTRACT_ROOT}"

FFMPEG_BINARY=$(find "${FFMPEG_EXTRACT_ROOT}" -name "ffmpeg.exe" | head -n 1)
if [[ -z "${FFMPEG_BINARY}" ]]; then
  echo "Unable to locate ffmpeg.exe in downloaded archive" >&2
  exit 1
fi

cp "${FFMPEG_BINARY}" "${FFMPEG_TARGET}"
trap 'rm -f "${FFMPEG_TARGET}"' EXIT

rm -rf "${PUBLISH_ROOT}"
dotnet publish "${REPO_ROOT}/src/FileConverter/FileConverter.csproj" \
  -c "${CONFIGURATION}" \
  -r "${RUNTIME_IDENTIFIER}" \
  --self-contained true \
  /p:PublishSingleFile=true \
  /p:IncludeNativeLibrariesForSelfExtract=true \
  /p:IncludeAllContentForSelfExtract=true \
  /p:PublishTrimmed=false \
  /p:EnableCompressionInSingleFile=true \
  -o "${PUBLISH_ROOT}"

rm -f "${ZIP_PATH}"
( cd "${PUBLISH_ROOT}" && zip -r "${ZIP_PATH}" . >/dev/null )

echo "Portable build created at ${ZIP_PATH}"