#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
source ./.public-env
docker build --build-arg DOTNET_VERSION="$DOTNET_VERSION" -t "$IMAGE" .