import os
import re
import subprocess
import sys

# Usage: python3 -I build.py [root] [solution-or-project]
# The root defaults to the main working tree; a fork passes the root of its own copy.
root = sys.argv[1] if len(sys.argv) > 1 else r"C:/Users/david/source/repos/FatturaFacile.Api"
target = sys.argv[2] if len(sys.argv) > 2 else "FatturaFacile.Api.slnx"
result = subprocess.run(
    ["dotnet", "build", target, "--no-incremental", "-nologo", "-v", "q", "-clp:NoSummary"],
    cwd=root,
    capture_output=True,
    text=True,
    encoding="utf-8",
    errors="replace",
)
seen = set()
pattern = re.compile(r"^(.*?)\((\d+),(\d+)\): (error|warning) (\w+): (.*?)(?: \[.*)?$")
count = 0
for line in (result.stdout + result.stderr).split("\n"):
    match = pattern.match(line.strip())
    if not match:
        continue
    path, row, col, kind, code, message = match.groups()
    key = (path, row, code)
    if key in seen:
        continue
    seen.add(key)
    count += 1
    short = os.path.basename(path)
    print("{}:{} {} {}".format(short, row, code, message[:150]))
print("TOTAL", count, "exit", result.returncode)
