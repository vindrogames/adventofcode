#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
source ./.public-env
mkdir -p src
docker run --rm -it -v "$PWD/src":/src "$IMAGE" \
  dotnet new console --framework "$FRAMEWORK" --name "$PROJECT" -o .