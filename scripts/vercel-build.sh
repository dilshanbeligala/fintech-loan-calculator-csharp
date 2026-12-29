#!/usr/bin/env bash
set -euo pipefail
export DOTNET_CLI_TELEMETRY_OPTOUT=1
export DOTNET_NOLOGO=1
export DOTNET_CLI_HOME="${HOME}"
SDK_VERSION=11.0.101
if ! command -v dotnet >/dev/null 2>&1 || ! dotnet --list-sdks | grep -q "^$SDK_VERSION "; then
  SDK_DIR="$HOME/.dotnet-lankaloan"
  INSTALL_SCRIPT="$(mktemp)"
  trap 'rm -f "$INSTALL_SCRIPT"' EXIT
  curl --fail --silent --show-error --location https://dot.net/v1/dotnet-install.sh --output "$INSTALL_SCRIPT"
  bash "$INSTALL_SCRIPT" --version "$SDK_VERSION" --install-dir "$SDK_DIR" --no-path
  export PATH="$SDK_DIR:$PATH"
fi
dotnet publish src/LankaLoan.Public/LankaLoan.Public.csproj -c Release -o .publish/public
test -f .publish/public/wwwroot/index.html
test -d .publish/public/wwwroot/_framework
