#!/usr/bin/env bash

set -euo pipefail
cd "$(dirname "$0")"

dotnet publish --os linux -c Release --sc --force

docker run --rm \
  -it \
  -v "$(pwd)/bin/Release/net10.0/linux-x64/publish:/app" \
  -w /app \
  debian:13 \
  /bin/bash -c "apt-get update && apt-get install -y ca-certificates libicu-dev curl && update-ca-certificates && ./Host.Cli && /bin/bash"