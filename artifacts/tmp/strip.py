import re
import sys

for path in sys.argv[1:]:
    text = open(path, encoding="utf-8").read()
    out = []
    skip_depth = 0
    in_attr = False
    for line in text.split("\n"):
        s = line.strip()
        if in_attr:
            skip_depth += line.count("[") - line.count("]")
            if skip_depth <= 0:
                in_attr = False
            continue
        if s.startswith("#[OA\\"):
            skip_depth = line.count("[") - line.count("]")
            if skip_depth > 0:
                in_attr = True
            continue
        if not s or s.startswith("use ") or s.startswith("*") or s.startswith("/**") or s.startswith("//"):
            continue
        out.append(line)
    print("=== " + path)
    print("\n".join(out))
