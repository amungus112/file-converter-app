#!/bin/bash

# Build script for FileConverter
# This script publishes the .NET application as self-contained for Windows

set -e

CONFIGURATION="Release"
PROJECT_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
SRC_DIR="$PROJECT_ROOT/src/FileConverter"
PUBLISH_DIR="$PROJECT_ROOT/publish"
OUTPUT_DIR="$PROJECT_ROOT/output"

echo "========================================"
echo "FileConverter Build Script"
echo "========================================"
echo ""

# Clean previous builds
echo "Cleaning previous builds..."
rm -rf "$PUBLISH_DIR"
rm -rf "$OUTPUT_DIR"
mkdir -p "$PUBLISH_DIR"
mkdir -p "$OUTPUT_DIR"
echo "Clean completed."
echo ""

# Restore NuGet packages
echo "Restoring NuGet packages..."
cd "$SRC_DIR"
dotnet restore
echo "Restore completed."
echo ""

# Publish self-contained .NET application
echo "Publishing self-contained .NET 8 application..."
echo "  Configuration: $CONFIGURATION"
echo "  Runtime: win-x64 (self-contained)"
echo "  Output: $PUBLISH_DIR"
echo ""

dotnet publish \
    --configuration "$CONFIGURATION" \
    --runtime win-x64 \
    --self-contained true \
    --output "$PUBLISH_DIR" \
    -p:PublishSingleFile=false \
    -p:PublishTrimmed=false \
    -p:IncludeNativeLibrariesForSelfExtract=true \
    -p:EnableCompressionInSingleFile=true

echo ""
echo "Publish completed successfully!"
echo ""

# Display publish output info
echo "========================================"
echo "Published Files Summary"
echo "========================================"
TOTAL_FILES=$(find "$PUBLISH_DIR" -type f | wc -l)
TOTAL_SIZE=$(du -sh "$PUBLISH_DIR" | cut -f1)
echo "Total files: $TOTAL_FILES"
echo "Total size: $TOTAL_SIZE"
echo "Location: $PUBLISH_DIR"
echo ""

echo "========================================"
echo "Next Steps"
echo "========================================"
echo ""
echo "The application has been published successfully!"
echo ""
echo "To create the Windows installer:"
echo "1. Transfer the published files to a Windows machine"
echo "2. Install Inno Setup 6 from: https://jrsoftware.org/isinfo.php"
echo "3. Run the build.ps1 PowerShell script, or"
echo "4. Open installer/FileConverterSetup.iss in Inno Setup and compile"
echo ""
echo "The installer will create FileConverterSetup.exe - a traditional"
echo "Windows GUI installer with visual wizard dialogs."
echo ""
echo "Published files location: $PUBLISH_DIR"
echo ""
