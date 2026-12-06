p = r"C:\Users\david\source\repos\FatturaFacile.Api.w5\FatturaFacile.Application\Buying\Rfqs\RfqLineWriter.cs"
s = open(p, encoding="utf-8").read()
a = s.index("    private async Task<RfqLine> AddLineCoreAsync")
b = s.index("    /// <summary>\n    /// Makes the invited suppliers")
block = s[a:b]
s = s[:a] + s[b:]
c = s.index("    private async Task ReplaceLinesCoreAsync")
s = s[:c] + block + s[c:]
open(p, "w", encoding="utf-8").write(s)
print("ok")
