import os

D = os.path.dirname(os.path.abspath(__file__))
R = "C:/Users/david/source/repos/FatturaFacile.Api.w2/FatturaFacile.Application/Buying/"


def rep(path, old, nw, count=1):
    t = open(path, encoding="utf-8").read()
    if old not in t:
        raise SystemExit("missing in " + path + ": " + old[:80])
    open(path, "w", encoding="utf-8", newline="\n").write(t.replace(old, nw, count))


def g(name):
    return os.path.join(D, name)


# BuyingPeriod split
rep(g("h_srm.py"), """    public static async Task<(DateOnly From, DateOnly To)> ResolveAsync(string? from, string? to, ITenantCalendar calendar, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(calendar);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return (BuyingQueryRules.ReadDate(from) ?? new DateOnly(today.Year, 1, 1), BuyingQueryRules.ReadDate(to) ?? today);
    }
""", """    public static Task<(DateOnly From, DateOnly To)> ResolveAsync(string? from, string? to, ITenantCalendar calendar, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(calendar);
        return ResolveCoreAsync(from, to, calendar, cancellationToken);
    }

    private static async Task<(DateOnly From, DateOnly To)> ResolveCoreAsync(string? from, string? to, ITenantCalendar calendar, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return (BuyingQueryRules.ReadDate(from) ?? new DateOnly(today.Year, 1, 1), BuyingQueryRules.ReadDate(to) ?? today);
    }
""")

# catalog assembler split
rep(g("h_catalogs.py"), """    public async Task<SupplierCatalogDto> AssembleAsync(SupplierCatalog catalog, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        var rows""", """    public Task<SupplierCatalogDto> AssembleAsync(SupplierCatalog catalog, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        return AssembleCoreAsync(catalog, cancellationToken);
    }

    private async Task<SupplierCatalogDto> AssembleCoreAsync(SupplierCatalog catalog, CancellationToken cancellationToken)
    {
        var rows""")

# Applies
rep(g("h_catalogs.py"), """        if (price.ValidTo is { } end && end < on)
        {
            return false;
        }

        return currency is null || string.Equals(price.Currency, currency, StringComparison.Ordinal);""", """        return (price.ValidTo is null || price.ValidTo >= on) && (currency is null || string.Equals(price.Currency, currency, StringComparison.Ordinal));""")
rep(g("h_catalogs.py"), """        ArgumentNullException.ThrowIfNull(catalog);
        return AddPriceCoreAsync(""", """        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(currency);
        return AddPriceCoreAsync(""")

# RiskOf
rep(g("h_qualification.py"), """        if (otif < 80m)
        {
            return "high";
        }

        return otif < 95m ? "medium" : "low";""", """        return otif switch
        {
            < 80m => "high",
            < 95m => "medium",
            _ => "low",
        };""")

# StatusOf
rep(g("h_srm.py"), """        if (listPrice is not { } list || list <= 0m || invoiced <= list)
        {
            return "ok";
        }

        return ((invoiced - list) * 100m / list) > tolerance ? "above_list" : "ok";
    }
""", """        return AboveList(invoiced, listPrice, tolerance) ? "above_list" : "ok";
    }

    private static bool AboveList(decimal invoiced, decimal? listPrice, decimal tolerance) =>
        listPrice is > 0m and { } list && invoiced > list && ((invoiced - list) * 100m / list) > tolerance;
""")

# Covers
rep(g("h_approvals.py"), """    private static bool Covers(ApprovalMatrixTier tier, decimal amount)
    {
        if (tier.ThresholdMin is { } min && (tier.ThresholdMinInclusive ? amount < min : amount <= min))
        {
            return false;
        }

        return tier.ThresholdMax is not { } max || amount <= max;
    }
""", """    private static bool Covers(ApprovalMatrixTier tier, decimal amount) => AboveMinimum(tier, amount) && BelowMaximum(tier, amount);

    private static bool AboveMinimum(ApprovalMatrixTier tier, decimal amount) =>
        tier.ThresholdMin is not { } min || (tier.ThresholdMinInclusive ? amount >= min : amount > min);

    private static bool BelowMaximum(ApprovalMatrixTier tier, decimal amount) => tier.ThresholdMax is not { } max || amount <= max;
""")

# Scorecards sort
rep(g("h_srm.py"), """List<SupplierRatingDto> list;
if (string.Equals(sort, "name", StringComparison.Ordinal))
{
    list = [.. descending ? rows.OrderByDescending(r => r.SupplierName, StringComparer.OrdinalIgnoreCase) : rows.OrderBy(r => r.SupplierName, StringComparer.OrdinalIgnoreCase)];
}
else if (descending)
{
    list = [.. rows.OrderBy(r => Value(r) is null).ThenByDescending(Value).ThenBy(r => r.SupplierName, StringComparer.OrdinalIgnoreCase)];
}
else
{
    list = [.. rows.OrderBy(r => Value(r) is null).ThenBy(Value).ThenBy(r => r.SupplierName, StringComparer.OrdinalIgnoreCase)];
}
""", """IEnumerable<SupplierRatingDto> ordered = (string.Equals(sort, "name", StringComparison.Ordinal), descending) switch
{
    (true, true) => rows.OrderByDescending(r => r.SupplierName, StringComparer.OrdinalIgnoreCase),
    (true, false) => rows.OrderBy(r => r.SupplierName, StringComparer.OrdinalIgnoreCase),
    (false, true) => rows.OrderBy(r => Value(r) is null).ThenByDescending(Value).ThenBy(r => r.SupplierName, StringComparer.OrdinalIgnoreCase),
    _ => rows.OrderBy(r => Value(r) is null).ThenBy(Value).ThenBy(r => r.SupplierName, StringComparer.OrdinalIgnoreCase),
};
List<SupplierRatingDto> list = [.. ordered];
""")

# handwritten files
rep(R + "Settings/ProcurementSettingsService.cs", "settings.ListAsync(null, cancellationToken)", "settings.ListAsync(predicate: null, cancellationToken)")
rep(R + "Settings/UpdateProcurementSettingsCommandHandler.cs", "using FatturaFacile.Domain.Repositories;\nusing FatturaFacile.Domain.Buying;\n", "using FatturaFacile.Domain.Buying;\nusing FatturaFacile.Domain.Repositories;\n")
q = R + "BuyingQueryRules.cs"
t = open(q, encoding="utf-8").read()
t = t.replace("        ArgumentNullException.ThrowIfNull(validator);\n        _ = validator.RuleFor(selector)", "        ArgumentNullException.ThrowIfNull(validator);\n        ArgumentNullException.ThrowIfNull(field);\n        _ = validator.RuleFor(selector)")
open(q, "w", encoding="utf-8", newline="\n").write(t)
print("ok")
