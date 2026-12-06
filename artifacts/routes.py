import re, sys
f = sys.argv[1]
for line in open(f, encoding="utf-8"):
    if not line.startswith("| `"):
        continue
    line = line.replace("`GET|HEAD`", "`GET`").replace("`PUT|PATCH`","`PUT`")
    c = [x.strip().strip("`") for x in line.split("|")[1:-1]]
    if len(c) < 5:
        continue
    ctl = c[3].split("\\")[-1]
    mods = re.findall(r"EnsureModuleAccess:([a-z_,]+)", c[4])
    print(c[0], c[1].replace("/api/v1", ""), ctl, "+".join(mods))
