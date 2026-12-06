import re
import sys

root = "C:/Users/david/source/repos/FatturaFacile.Api.w2/"
codes = set(sys.argv[1:])
seen = set()
for line in open("C:/Users/david/source/repos/FatturaFacile.Api/artifacts/w2/build.txt", encoding="utf-8"):
    m = re.match(r"(.+?)\((\d+),(\d+)\): (error|warning) (\w+): (.*)", line.strip())
    if not m:
        continue
    path, ln, col, _, code, msg = m.groups()
    if codes and code not in codes:
        continue
    key = (path, ln, code)
    if key in seen:
        continue
    seen.add(key)
    src = open(root + path.replace("\\", "/"), encoding="utf-8").read().split("\n")[int(ln) - 1]
    c = int(col) - 1
    print(f"{path.split(chr(92))[-1]}:{ln}:{col} {code} | {src.strip()[:150]}")
