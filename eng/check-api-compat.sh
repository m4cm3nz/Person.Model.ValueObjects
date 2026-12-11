#!/usr/bin/env bash
# Fails when the public API of the library breaks compatibility with the published 8.0.0 package.
#
# PERMANENT CHECK. It keeps clients of 8.0.0 safe while any 10.x version is supported. Do not remove it
# to make a build pass. The only accepted exception is listed, with its reason, in eng/ApiCompatSuppressions.xml.
# (Package validation in the csproj compares with the last 10.x release; this check compares with 8.0.0,
# which package validation cannot do because the target framework changed from net8.0 to net10.0.)
#
# Usage (from the repo root): eng/check-api-compat.sh
set -euo pipefail

BASELINE_VERSION="8.0.0"
# SHA-512 of the published 8.0.0 package (nuget.org). A published version never changes.
BASELINE_SHA512="e7c8ffb2b2f4d0a753e17e50f8d28bb9b31ab68a55f380b24373a4edee24f3192557f910814a361790052262f35d3817dbd75f87f1dfd2919a421242561ef81a"
BASELINE_URL="https://api.nuget.org/v3-flatcontainer/person.model.valueobjects/${BASELINE_VERSION}/person.model.valueobjects.${BASELINE_VERSION}.nupkg"
DLL="Person.Model.ValueObjects.dll"

cd "$(dirname "$0")/.."
work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT

echo "Downloading baseline package ${BASELINE_VERSION}"
curl -fsSL "$BASELINE_URL" -o "$work/baseline.nupkg"
echo "${BASELINE_SHA512}  $work/baseline.nupkg" | sha512sum --check --status \
  || { echo "ERROR: SHA-512 of the ${BASELINE_VERSION} package does not match." >&2; exit 1; }
unzip -q "$work/baseline.nupkg" "lib/net8.0/${DLL}" -d "$work/old"

echo "Building the current library"
dotnet tool restore
dotnet build Person.Model.ValueObjects/Person.Model.ValueObjects.csproj \
  -c Release -o "$work/new" -p:CopyLocalLockFileAssemblies=true --nologo -v quiet

# References: build dependencies plus the .NET shared framework. Without them ApiCompat checks less.
fx="$(ls -d "$(dirname "$(dotnet --list-runtimes | grep -m1 'Microsoft.NETCore.App 10\.' | sed 's/.*\[\(.*\)\]/\1/')")"/Microsoft.NETCore.App/10.* | head -1)"
echo "Comparing with ${BASELINE_VERSION} (framework: ${fx})"
output="$(dotnet tool run apicompat -- \
  -l "$work/old/lib/net8.0/${DLL}" -r "$work/new/${DLL}" \
  --left-assembly-references "$work/new,$fx" --right-assembly-references "$work/new,$fx" \
  --suppression-file eng/ApiCompatSuppressions.xml 2>&1)" \
  || { echo "$output"; echo "ERROR: public API is not compatible with ${BASELINE_VERSION}." >&2; exit 1; }
echo "$output"
if grep -q "Could not resolve reference" <<<"$output"; then
  echo "ERROR: ApiCompat could not resolve all references; the check is incomplete." >&2
  exit 1
fi
