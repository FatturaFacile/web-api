import os
import re

D = os.path.dirname(os.path.abspath(__file__))


def rep(name, old, new, count=1):
    p = os.path.join(D, name)
    s = open(p, encoding="utf-8").read()
    if old not in s:
        raise SystemExit("missing in " + name + ": " + old[:80])
    s = s.replace(old, new) if count == 0 else s.replace(old, new, count)
    open(p, "w", encoding="utf-8", newline="\n").write(s)


# ---- gen_app: duplicate word, using order, optional guid rule
rep("gen_app.py", 'd = "the \\"" + snake', 'd = "\\"" + snake')
rep("gen_app.py", '    cmd += "".join("using " + u + ";\\n" for u in uses)', '    cmd += "".join("using " + u + ";\\n" for u in sorted(set(uses), key=lambda x: (not x.startswith("System"), x)))')
rep("gen_app.py", '''        else:
            if req:
                val += "        _ = RuleFor(" + sel + ").NotNull()''', '''        else:
            if kind == "guid" and not req:
                val += "        _ = RuleFor(" + sel + ").NotEqual(Guid.Empty).WithMessage(SbcRules.Selected(\\"" + snake + "\\")).OverridePropertyName(\\"" + snake + "\\");\\n"
            if req:
                val += "        _ = RuleFor(" + sel + ").NotNull()''')

# ---- gen_handlers: no request parameter, fields before Handle
rep("gen_handlers.py", '''    text += "    /// <inheritdoc/>\\n    public Task<" + result + "> Handle(" + req + " request, CancellationToken cancellationToken)\\n    {\\n"
    text += "        ArgumentNullException.ThrowIfNull(request);\\n        return HandleCoreAsync(request, cancellationToken);\\n    }\\n"''', '''    no_request = kind in ("query", "command") and not spec.get("params")
    for field in spec.get("fields", []):
        text += field + "\\n\\n"
    text += "    /// <inheritdoc/>\\n    public Task<" + result + "> Handle(" + req + " request, CancellationToken cancellationToken)\\n    {\\n"
    text += "        ArgumentNullException.ThrowIfNull(request);\\n        return HandleCoreAsync(" + ("" if no_request else "request, ") + "cancellationToken);\\n    }\\n"''')
rep("gen_handlers.py", '''    text += "\\n    private async Task<" + result + "> HandleCoreAsync(" + req + " request, CancellationToken cancellationToken)\\n    {\\n"''', '''    text += "\\n    private async Task<" + result + "> HandleCoreAsync(" + ("" if no_request else req + " request, ") + "CancellationToken cancellationToken)\\n    {\\n"''')

# ---- suppliers
rep("h_suppliers.py", "contact.SetLegalProfile(null, companyName, null, null);", "contact.SetLegalProfile(legalType: null, companyName, firstName: null, lastName: null);")
rep("h_suppliers.py", "contact.SetFiscalIdentifiers(vatNumber, fiscalCode, null, null);", "contact.SetFiscalIdentifiers(vatNumber, fiscalCode, uidNumber: null, eoriNumber: null);")

# ---- all specs: named null for ListAsync
for f in ("h_catalogs.py", "h_contracts.py", "h_qualification.py", "h_srm.py", "h_approvals.py"):
    p = os.path.join(D, f)
    s = open(p, encoding="utf-8").read()
    s = s.replace("ListAsync(null, ", "ListAsync(predicate: null, ")
    s = s.replace("OrdersAsync(null, null, null, contract.Id, cancellationToken)", "OrdersAsync(from: null, to: null, supplierId: null, contract.Id, cancellationToken)")
    s = s.replace("OrdersAsync(from, to, supplier.Id, null, cancellationToken)", "OrdersAsync(from, to, supplier.Id, contractId: null, cancellationToken)")
    s = s.replace("OrdersAsync(start, end, supplier.Id, null, cancellationToken)", "OrdersAsync(start, end, supplier.Id, contractId: null, cancellationToken)")
    s = s.replace("OrdersAsync(from, to, null, null, cancellationToken)", "OrdersAsync(from, to, supplierId: null, contractId: null, cancellationToken)")
    s = s.replace("OrdersAsync(null, null, null, null, cancellationToken)", "OrdersAsync(from: null, to: null, supplierId: null, contractId: null, cancellationToken)")
    open(p, "w", encoding="utf-8", newline="\n").write(s)

# ---- catalogs
rep("h_catalogs.py", 'usings=["FatturaFacile.Application.Buying.Contracts", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Repositories"],\n         deps=[("IRepository<SupplierCatalog>", "catalogs"), ("IRepository<SupplierPriceList>", "prices"), ("IUnitOfWork", "unitOfWork")]', 'usings=["FatturaFacile.Application.Buying.Contracts", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Repositories"],\n         deps=[("IRepository<SupplierCatalog>", "catalogs"), ("IRepository<SupplierPriceList>", "prices"), ("IUnitOfWork", "unitOfWork")]'.replace('"FatturaFacile.Application.Buying.Contracts", ', ""))
rep("h_catalogs.py", "PriceForAsync(catalog.Id, quantity, on, null, cancellationToken)", "PriceForAsync(catalog.Id, quantity, on, currency: null, cancellationToken)")
rep("h_catalogs.py", "PriceForAsync(entry.Id, quantity, on, null, cancellationToken)", "PriceForAsync(entry.Id, quantity, on, currency: null, cancellationToken)")
rep("h_catalogs.py", 'usings=["AutoMapper", "FatturaFacile.Application.Abstractions", "FatturaFacile.Application.Sales.Documents", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Repositories"],\n         deps=[("IRepository<SupplierCatalog>", "catalogs"), ("SupplierPriceService", "service"), ("ITenantCalendar", "calendar"), ("IMapper", "mapper")]', 'usings=["AutoMapper", "FatturaFacile.Application.Sales.Documents", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Repositories"],\n         deps=[("IRepository<SupplierCatalog>", "catalogs"), ("SupplierPriceService", "service"), ("ITenantCalendar", "calendar"), ("IMapper", "mapper")]')
rep("h_catalogs.py", """        var code = currency?.ToUpperInvariant();
        var rows = await prices.ListAsync(
            p => p.SupplierCatalogId == catalogId && p.ValidFrom <= on && (p.ValidTo == null || p.ValidTo >= on) && p.MinQuantity <= quantity && (code == null || p.Currency == code),
            cancellationToken).ConfigureAwait(false);
        return rows.OrderByDescending(p => p.MinQuantity).ThenByDescending(p => p.ValidFrom).FirstOrDefault();""", """        var code = currency?.ToUpperInvariant();
        var rows = await prices.ListAsync(p => p.SupplierCatalogId == catalogId, cancellationToken).ConfigureAwait(false);
        return rows
            .Where(p => Applies(p, quantity, on, code))
            .OrderByDescending(p => p.MinQuantity)
            .ThenByDescending(p => p.ValidFrom)
            .FirstOrDefault();""")
rep("h_catalogs.py", """    private async Task<SupplierPriceList> AddPriceCoreAsync(""", """    private static bool Applies(SupplierPriceList price, decimal quantity, DateOnly on, string? currency)
    {
        if (price.ValidFrom > on || price.MinQuantity > quantity)
        {
            return false;
        }

        if (price.ValidTo is { } end && end < on)
        {
            return false;
        }

        return currency is null || string.Equals(price.Currency, currency, StringComparison.Ordinal);
    }

    private static bool Overlaps(SupplierPriceList existing, DateOnly validFrom, DateOnly? validTo) =>
        (existing.ValidTo is null || existing.ValidTo >= validFrom) && (validTo is null || existing.ValidFrom <= validTo);

    private async Task<SupplierPriceList> AddPriceCoreAsync(""")
rep("h_catalogs.py", """        var overlaps = await prices.AnyAsync(
            p => p.SupplierCatalogId == catalog.Id
                && p.Currency == code
                && p.MinQuantity == quantity
                && (p.ValidTo == null || p.ValidTo >= validFrom)
                && (validTo == null || p.ValidFrom <= validTo),
            cancellationToken).ConfigureAwait(false);
        if (overlaps)""", """        var sameBreak = await prices.ListAsync(p => p.SupplierCatalogId == catalog.Id && p.Currency == code && p.MinQuantity == quantity, cancellationToken).ConfigureAwait(false);
        if (sameBreak.Any(p => Overlaps(p, validFrom, validTo)))""")

# ---- contracts
rep("h_contracts.py", "private static List<ContractBalanceAlertDto> AlertsOf(bool hasCeiling, decimal ordered, decimal ceiling, decimal? usedPercent, decimal threshold, decimal? shortfall, SupplierContract contract, DateOnly asOf)", "private static List<ContractBalanceAlertDto> AlertsOf(bool hasCeiling, decimal ordered, decimal ceiling, decimal? usedPercent, decimal threshold, decimal? shortfall, int daysLeft)")
rep("h_contracts.py", "            var daysLeft = contract.EndsAt.DayNumber - asOf.DayNumber;\n", "")
rep("h_contracts.py", "AlertsOf(hasCeiling, ordered, ceiling, used, threshold, shortfall, contract, asOf));", "AlertsOf(hasCeiling, ordered, ceiling, used, threshold, shortfall, contract.EndsAt.DayNumber - asOf.DayNumber));")
rep("h_contracts.py", """contract.MinimumSpendAmount = request.MinimumSpendAmount.HasValue ? (request.MinimumSpendAmount.Value is { } minimum ? Math.Round(minimum, 2, MidpointRounding.AwayFromZero) : null) : contract.MinimumSpendAmount;""", """contract.MinimumSpendAmount = request.MinimumSpendAmount.HasValue ? Money(request.MinimumSpendAmount.Value) : contract.MinimumSpendAmount;""")
rep("h_contracts.py", """         deps=[("IRepository<SupplierContract>", "contracts"), ("IUnitOfWork", "unitOfWork"), ("IMapper", "mapper")],
         body=\"\"\"
var contract = await contracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
    ?? throw EntityNotFoundException.For(nameof(SupplierContract), request.Id);
\"\"\" + LOCKED + \"\"\"
contract.ContractNumber""", """         deps=[("IRepository<SupplierContract>", "contracts"), ("IUnitOfWork", "unitOfWork"), ("IMapper", "mapper")],
         members=["    private static decimal? Money(decimal? value) => value is { } amount ? Math.Round(amount, 2, MidpointRounding.AwayFromZero) : null;"],
         body=\"\"\"
var contract = await contracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
    ?? throw EntityNotFoundException.For(nameof(SupplierContract), request.Id);
\"\"\" + LOCKED + \"\"\"
contract.ContractNumber""")
rep("h_contracts.py", 'usings=["FatturaFacile.Application.Purchases.Orders", "FatturaFacile.Application.Sales.Documents",', 'usings=["System.Globalization", "FatturaFacile.Application.Messaging", "FatturaFacile.Application.Purchases.Orders", "FatturaFacile.Application.Sales.Documents",')
rep("h_contracts.py", """    private static string LineKey(int index) => "lines." + index.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".supplier_contract_line_id";""", """    private static string LineKey(int index) => "lines." + index.ToString(CultureInfo.InvariantCulture) + ".supplier_contract_line_id";""")
rep("h_contracts.py", "$\"The agreed price of line {index + 1} is not valid on the order date.\"", "$\"The agreed price of line {(index + 1).ToString(CultureInfo.InvariantCulture)} is not valid on the order date.\"")
rep("h_contracts.py", "$\"Line {index + 1} exceeds the remaining quantity of the agreement ({(committed - contractLine.ReleasedQuantity).ToString(\"0.####\", System.Globalization.CultureInfo.InvariantCulture)}).\"", "$\"Line {(index + 1).ToString(CultureInfo.InvariantCulture)} exceeds the remaining quantity of the agreement ({(committed - contractLine.ReleasedQuantity).ToString(\"0.####\", CultureInfo.InvariantCulture)}).\"")
rep("h_contracts.py", "new PurchaseOrderLineInput(null, contractLine.Description,", "new PurchaseOrderLineInput(ProductId: null, contractLine.Description,")

# ---- qualification
rep("h_qualification.py", """            throw BuyingFieldErrors.Invalid("qualification_status", "A mandatory qualification document is expired: renew it before qualifying the supplier.");""", """            throw BuyingFieldErrors.Invalid("qualification_status", ExpiredDocumentMessage);""")
rep("h_qualification.py", """    /// <summary>
    /// Sets the qualification status of a supplier; a status that allows orders""", """    private const string ExpiredDocumentMessage = "A mandatory qualification document is expired: renew it before qualifying the supplier.";

    /// <summary>
    /// Sets the qualification status of a supplier; a status that allows orders""")
rep("h_qualification.py", "var risk = otif < 80m ? \"high\" : (otif < 95m ? \"medium\" : \"low\");", "var risk = RiskOf(otif);")
rep("h_qualification.py", "var firstMonth = (Math.Clamp(quarter, 1, 4) - 1) * 3 + 1;", "var firstMonth = ((Math.Clamp(quarter, 1, 4) - 1) * 3) + 1;")
rep("h_qualification.py", """    private async Task<SupplierScorecard> GenerateCoreAsync(""", """    private static string RiskOf(decimal otif)
    {
        if (otif < 80m)
        {
            return "high";
        }

        return otif < 95m ? "medium" : "low";
    }

    private async Task<SupplierScorecard> GenerateCoreAsync(""")
