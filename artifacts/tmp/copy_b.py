import os
import shutil

fork = r"C:/Users/david/source/repos/forks/forkB"
main = r"C:/Users/david/source/repos/FatturaFacile.Api"

dirs = [
    "FatturaFacile.Application/Sales/Receivables/Items",
    "FatturaFacile.Infrastructure/Receivables",
    "FatturaFacile.Api/Receivables",
    "tests/FatturaFacile.UnitTests/Application/Sales/Receivables/Items",
]
files = [
    "FatturaFacile.Api/Controllers/ReceivablesItemsController.cs",
    "FatturaFacile.Api/Controllers/ReceivablesCustomerController.cs",
    "FatturaFacile.Api/Controllers/CustomerLedgerController.cs",
    "tests/FatturaFacile.IntegrationTests/Support/ReceivablesItemsTestSupport.cs",
    "tests/FatturaFacile.IntegrationTests/Http/ReceivablesItemsTests.cs",
    "tests/FatturaFacile.IntegrationTests/Http/ReceivablesCustomerTests.cs",
    "tests/FatturaFacile.IntegrationTests/Http/ReceivablesItemsCrossCuttingTests.cs",
]
for d in dirs:
    for name in os.listdir(os.path.join(fork, d)):
        files.append(d + "/" + name)

copied = 0
for rel in files:
    source = os.path.join(fork, rel)
    target = os.path.join(main, rel)
    if os.path.exists(target):
        print("SKIP exists", rel)
        continue
    os.makedirs(os.path.dirname(target), exist_ok=True)
    shutil.copyfile(source, target)
    copied += 1
print("copied", copied)
