import sys

p = sys.argv[1] + "/FatturaFacile.Domain/Buying/ApprovalTargets.cs"
s = open(p, encoding="utf-8").read()
b = chr(92)
out = []
for line in s.split("\n"):
    if "public const string" in line and b in line and (b + b) not in line:
        i = line.index('"')
        j = line.rindex('"')
        line = line[:i] + line[i:j].replace(b, b + b) + line[j:]
    out.append(line)
open(p, "w", encoding="utf-8", newline="\n").write("\n".join(out))
