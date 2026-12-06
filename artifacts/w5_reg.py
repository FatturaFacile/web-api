p = r"C:\Users\david\source\repos\FatturaFacile.Api.w5\FatturaFacile.Application\ApplicationLayerRegistration.cs"
s = open(p, encoding="utf-8").read()
s = s.replace('        "FatturaFacile.Application.Catalog",\n', '        "FatturaFacile.Application.Buying.Requisitions",\n        "FatturaFacile.Application.Buying.Rfqs",\n        "FatturaFacile.Application.Catalog",\n', 1)
s = s.replace('            cfg.AddProfile<PurchasesMappingProfile>();\n', '            cfg.AddProfile<PurchasesMappingProfile>();\n            cfg.AddProfile<BuyingMappingProfile>();\n', 1)
s = s.replace('        _ = services.AddPurchases();\n', '        _ = services.AddPurchases();\n        _ = services.AddBuying();\n', 1)
if "using FatturaFacile.Application.Buying;" not in s:
    s = s.replace("using FatturaFacile.Application.Catalog", "using FatturaFacile.Application.Buying;\nusing FatturaFacile.Application.Catalog", 1)
open(p, "w", encoding="utf-8").write(s)
