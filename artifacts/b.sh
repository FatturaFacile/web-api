#!/bin/sh
cd /c/Users/david/source/repos/FatturaFacile.Api.w5
dotnet build "$1" --no-incremental -nologo -v q 2>&1 | grep -E "error|warning" | grep -v "Warn\|Error(s)" | sed -E 's/C:.Users.david.source.repos.FatturaFacile.Api.w5.//; s/ \[.*//; s/\(https[^)]*\)//' | sort -u > /c/Users/david/source/repos/FatturaFacile.Api/artifacts/b.out
wc -l < /c/Users/david/source/repos/FatturaFacile.Api/artifacts/b.out
