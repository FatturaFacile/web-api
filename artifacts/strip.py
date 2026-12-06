import re, sys

# Strips PHP docblocks, comments, imports and OpenAPI attribute blocks (balanced brackets) from the given files.
out = []
for path in sys.argv[1:]:
    s = open(path, encoding="utf-8").read()
    i = 0
    res = []
    while i < len(s):
        if s.startswith("#[", i):
            depth = 0
            j = i + 1
            while j < len(s):
                if s[j] == "[":
                    depth += 1
                elif s[j] == "]":
                    depth -= 1
                    if depth == 0:
                        break
                j += 1
            i = j + 1
            continue
        res.append(s[i])
        i += 1
    s = "".join(res)
    s = re.sub(r"/\*.*?\*/", "", s, flags=re.S)
    lines = [l.rstrip() for l in s.splitlines() if l.strip() and not l.strip().startswith("//") and not l.startswith("use ") and "declare(strict" not in l]
    out.append("=== " + path)
    out.extend(lines)
print("\n".join(out))
