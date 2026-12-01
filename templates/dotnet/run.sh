#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
source ./.public-env
docker run --rm -it -v "$PWD/src":/src "$IMAGE" dotnet run "$@"