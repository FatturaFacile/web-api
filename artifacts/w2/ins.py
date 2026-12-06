import sys
root = sys.argv[1]
p = root + "/FatturaFacile.Infrastructure/Persistence/ApplicationDbContext.cs"
s = open(p, encoding="utf-8").read()
snip = open(sys.argv[2], encoding="utf-8").read()
if "DbSet<ProcurementSetting>" in s:
    sys.exit(0)
anchor = "    /// <summary>\n    /// Gets the credit profiles of the customers.\n    /// </summary>"
assert anchor in s
s = s.replace(anchor, snip.rstrip("\n") + "\n\n" + anchor, 1)
s = s.replace("using FatturaFacile.Domain.Catalog;", "using FatturaFacile.Domain.Buying;\nusing FatturaFacile.Domain.Catalog;", 1)
open(p, "w", encoding="utf-8", newline="\n").write(s)
