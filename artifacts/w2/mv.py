p = r"C:/Users/david/source/repos/FatturaFacile.Api.w2/FatturaFacile.Domain/Primitives/BaseEnterpriseEntity.cs"
s = open(p, encoding="utf-8").read()
block_start = s.index("    /// <summary>\n    /// Replaces the generated identifier")
block_end = s.index("    /// <inheritdoc/>\n    public void EnsureIdentity()")
block = s[block_start:block_end]
s = s[:block_start] + s[block_end:]
s = s.rstrip()
assert s.endswith("}")
s = s[:-1].rstrip("\n") + "\n\n" + block.rstrip("\n") + "\n}\n"
open(p, "w", encoding="utf-8", newline="\n").write(s)
