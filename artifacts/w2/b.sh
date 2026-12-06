#!/bin/bash
cd /c/Users/david/source/repos/FatturaFacile.Api.w2
dotnet build "$1" --no-incremental 2>&1 | grep -E "error|warning" | sed -E 's/\[[^]]*\]//' | sed -E 's/\(https[^)]*\)//' | sed -E 's|^.*FatturaFacile\.Api\.w2.||' | sort -u > /c/Users/david/source/repos/FatturaFacile.Api/artifacts/w2/build.txt
wc -l < /c/Users/david/source/repos/FatturaFacile.Api/artifacts/w2/build.txt
