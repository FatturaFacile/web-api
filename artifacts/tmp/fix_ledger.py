import sys
p = sys.argv[1]
s = open(p, encoding="utf-8").read()
helper = '''    private static CustomerLedgerEntryDetails Details(decimal debit, decimal credit) =>
        new(Guid.NewGuid(), Today, "INV-1", debit, credit, 10m, "EUR", 1m, "note");

'''
assert helper in s
s = s.replace(helper, "")
idx = s.rstrip().rfind("}")
s = s[:idx].rstrip("\n") + "\n\n" + helper.rstrip("\n") + "\n}\n"
open(p, "w", encoding="utf-8", newline="").write(s)
