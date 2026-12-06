import os

D = os.path.dirname(os.path.abspath(__file__))


def read(name):
    return open(os.path.join(D, name), encoding="utf-8").read()


def write(name, s):
    open(os.path.join(D, name), "w", encoding="utf-8", newline="\n").write(s)


def rep(name, old, new):
    s = read(name)
    if old not in s:
        raise SystemExit("missing in " + name + ": " + old[:90])
    write(name, s.replace(old, new, 1))


# ---- approvals: service rewrite
s = read("h_approvals.py")
a = s.index('    dict(name="ApprovalMatrixService"')
b = s.index('    dict(name="SupplierInvoiceApprovalSnapshot"')
s = s[:a] + read("matrix_service.txt") + s[b:]
write("h_approvals.py", s)

rep("h_approvals.py", """         usings=["FatturaFacile.Domain.Buying"], deps=[("ApprovalMatrixService", "service")],
         body=\"\"\"
var tiers = request.Tiers.Value!;
await service.EnsureApproversAsync(tiers, cancellationToken).ConfigureAwait(false);
var target = request.Target.Value!;
var matrix = await service.CreateAsync(target[..Math.Min(8, target.Length)].ToUpperInvariant(), ApprovalTargets.ProcurementKeys[target], request.Name.Value!, request.CostCenterId.Value, tiers, cancellationToken).ConfigureAwait(false);""", """         usings=["FatturaFacile.Application.Sales.Receivables", "FatturaFacile.Domain.Buying"], deps=[("ApprovalMatrixService", "service"), ("ReceivablesSettings", "receivables")],
         body=\"\"\"
var tiers = request.Tiers.Value!;
await service.EnsureApproversAsync(tiers, cancellationToken).ConfigureAwait(false);
var target = request.Target.Value!;
var currency = (await receivables.DefaultCurrencyAsync(cancellationToken).ConfigureAwait(false)).ToUpperInvariant();
var spec = new NewApprovalMatrix(target[..Math.Min(8, target.Length)].ToUpperInvariant(), ApprovalTargets.ProcurementKeys[target], request.Name.Value!, request.CostCenterId.Value, currency);
var matrix = await service.CreateAsync(spec, tiers, cancellationToken).ConfigureAwait(false);""")
rep("h_approvals.py", """         usings=["FatturaFacile.Domain.Buying"], deps=[("ApprovalMatrixService", "service")],
         body=\"\"\"
var tiers = request.Tiers.Value!;
await service.EnsureApproversAsync(tiers, cancellationToken).ConfigureAwait(false);
var matrix = await service.CreateAsync("PI", ApprovalTargets.PassiveInvoice, request.Name.Value!, request.CostCenterId.Value, tiers, cancellationToken).ConfigureAwait(false);""", """         usings=["FatturaFacile.Application.Sales.Receivables", "FatturaFacile.Domain.Buying"], deps=[("ApprovalMatrixService", "service"), ("ReceivablesSettings", "receivables")],
         body=\"\"\"
var tiers = request.Tiers.Value!;
await service.EnsureApproversAsync(tiers, cancellationToken).ConfigureAwait(false);
var currency = (await receivables.DefaultCurrencyAsync(cancellationToken).ConfigureAwait(false)).ToUpperInvariant();
var spec = new NewApprovalMatrix("PI", ApprovalTargets.PassiveInvoice, request.Name.Value!, request.CostCenterId.Value, currency);
var matrix = await service.CreateAsync(spec, tiers, cancellationToken).ConfigureAwait(false);""")
rep("h_approvals.py", """         members=["    private static readonly string[] SubmittableStatuses""", """         fields=["    private static readonly string[] SubmittableStatuses""")
rep("h_approvals.py", "invoice.Id, status, PassiveInvoiceStatuses.PaymentBlocking.Contains(status, StringComparer.Ordinal), costCenter, null, decidedAt, []);", "invoice.Id, status, PassiveInvoiceStatuses.PaymentBlocking.Contains(status, StringComparer.Ordinal), costCenter, WorkflowInstanceId: null, decidedAt, []);")

# ---- qualification: evaluation figures record
rep("h_qualification.py", """    dict(name="SupplierEvaluationRecorder", ns="Qualification",""", """    dict(name="SupplierEvaluationFigures", ns="Qualification", doc="The figures of a supplier evaluation to record.",
         record="/// <param name=\\"PeriodStart\\">The first day of the period.</param>\\n/// <param name=\\"PeriodEnd\\">The last day of the period.</param>\\n/// <param name=\\"OnTimeDeliveryRate\\">The on-time delivery rate.</param>\\n/// <param name=\\"QualityAcceptanceRate\\">The quality acceptance rate.</param>\\n/// <param name=\\"PriceCompetitivenessScore\\">The price competitiveness score.</param>\\n/// <param name=\\"OverallRating\\">The overall rating.</param>\\n/// <param name=\\"IsApprovedVendor\\">Whether the supplier stays on the approved vendor list.</param>\\n/// <param name=\\"Comments\\">The comments.</param>\\npublic sealed record SupplierEvaluationFigures(DateOnly PeriodStart, DateOnly PeriodEnd, decimal OnTimeDeliveryRate, decimal QualityAcceptanceRate, decimal PriceCompetitivenessScore, string OverallRating, bool IsApprovedVendor, string? Comments);\\n"),
    dict(name="SupplierEvaluationRecorder", ns="Qualification",""")
s = read("h_qualification.py")
a = s.index('    /// <summary>\n    /// Records an evaluation.')
b = s.index('"""),\n    dict(name="SupplierScorecardService"')
new_body = '''    /// <summary>
    /// Records an evaluation.
    /// </summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="figures">The figures of the evaluation.</param>
    /// <param name="evaluatorId">The evaluator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The evaluation.</returns>
    public Task<SupplierEvaluation> RecordAsync(Supplier supplier, SupplierEvaluationFigures figures, Guid evaluatorId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        ArgumentNullException.ThrowIfNull(figures);
        return RecordCoreAsync(supplier, figures, evaluatorId, cancellationToken);
    }

    private async Task<SupplierEvaluation> RecordCoreAsync(Supplier supplier, SupplierEvaluationFigures figures, Guid evaluatorId, CancellationToken cancellationToken)
    {
        var evaluation = new SupplierEvaluation
        {
            SupplierId = supplier.Id,
            EvaluationPeriodStart = figures.PeriodStart,
            EvaluationPeriodEnd = figures.PeriodEnd,
            OnTimeDeliveryRate = Math.Round(figures.OnTimeDeliveryRate, 2, MidpointRounding.AwayFromZero),
            QualityAcceptanceRate = Math.Round(figures.QualityAcceptanceRate, 2, MidpointRounding.AwayFromZero),
            PriceCompetitivenessScore = Math.Round(figures.PriceCompetitivenessScore, 2, MidpointRounding.AwayFromZero),
            OverallRating = figures.OverallRating,
            IsApprovedVendor = figures.IsApprovedVendor,
            EvaluatorUserId = evaluatorId,
            Comments = figures.Comments,
        };
        evaluation.AssignTenant(supplier.TenantId);
        await evaluations.AddAsync(evaluation, cancellationToken).ConfigureAwait(false);
        supplier.Rating = figures.OverallRating;
        supplier.IsApprovedVendor = figures.IsApprovedVendor;
        suppliers.Update(supplier);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return evaluation;
    }
'''
s = s[:a] + new_body + s[b:]
write("h_qualification.py", s)
rep("h_qualification.py", """var evaluation = await recorder.RecordAsync(
    supplier,
    from,
    to,
    metrics.OnTimeDeliveryRate ?? 100m,
    metrics.QualityAcceptanceRate ?? 100m,
    metrics.PriceCompetitivenessScore ?? 100m,
    metrics.OverallRating ?? BuyingRatings.A,
    supplier.IsApprovedVendor,
    currentUser.UserId ?? Guid.Empty,
    request.Comments.Value,
    cancellationToken).ConfigureAwait(false);""", """var figures = new SupplierEvaluationFigures(
    from,
    to,
    metrics.OnTimeDeliveryRate ?? 100m,
    metrics.QualityAcceptanceRate ?? 100m,
    metrics.PriceCompetitivenessScore ?? 100m,
    metrics.OverallRating ?? BuyingRatings.A,
    supplier.IsApprovedVendor,
    request.Comments.Value);
var evaluation = await recorder.RecordAsync(supplier, figures, currentUser.UserId ?? Guid.Empty, cancellationToken).ConfigureAwait(false);""")
rep("h_qualification.py", """var evaluation = await recorder.RecordAsync(
    supplier,
    request.EvaluationPeriodStart.Value!.Value,
    request.EvaluationPeriodEnd.Value!.Value,
    request.OnTimeDeliveryRate.Value!.Value,
    request.QualityAcceptanceRate.Value!.Value,
    request.PriceCompetitivenessScore.Value!.Value,
    request.OverallRating.Value!,
    request.IsApprovedVendor.Value!.Value,
    currentUser.UserId ?? Guid.Empty,
    request.Comments.Value,
    cancellationToken).ConfigureAwait(false);""", """var figures = new SupplierEvaluationFigures(
    request.EvaluationPeriodStart.Value!.Value,
    request.EvaluationPeriodEnd.Value!.Value,
    request.OnTimeDeliveryRate.Value!.Value,
    request.QualityAcceptanceRate.Value!.Value,
    request.PriceCompetitivenessScore.Value!.Value,
    request.OverallRating.Value!,
    request.IsApprovedVendor.Value!.Value,
    request.Comments.Value);
var evaluation = await recorder.RecordAsync(supplier, figures, currentUser.UserId ?? Guid.Empty, cancellationToken).ConfigureAwait(false);""")

# ---- srm: checker, flow, list scorecards, dashboard
rep("h_srm.py", """         deps=[("IBuyingFigures", "figures"), ("IRepository<SupplierCatalog>", "catalogs"), ("IRepository<SupplierPriceList>", "prices")],
         body=\"\"\"
    /// <summary>
    /// Checks the lines against an order.""", """         deps=[("IRepository<SupplierCatalog>", "catalogs"), ("IRepository<SupplierPriceList>", "prices")],
         body=\"\"\"
    /// <summary>
    /// Checks the lines against an order.""")
rep("h_srm.py", """        if (Math.Abs(percent) > tolerance)
        {
            return invoiced > ordered ? "above_order" : "below_order";
        }

        return listPrice is > 0m && invoiced > listPrice && ((invoiced - listPrice.Value) * 100m / listPrice.Value) > tolerance ? "above_list" : "ok";""", """        if (Math.Abs(percent) > tolerance)
        {
            return invoiced > ordered ? "above_order" : "below_order";
        }

        if (listPrice is not { } list || list <= 0m || invoiced <= list)
        {
            return "ok";
        }

        return ((invoiced - list) * 100m / list) > tolerance ? "above_list" : "ok";""")
rep("h_srm.py", """        var rows = await prices.ListAsync(
            p => p.SupplierCatalogId == catalogId && p.MinQuantity <= quantity && p.ValidFrom <= on && (p.ValidTo == null || p.ValidTo >= on),
            cancellationToken).ConfigureAwait(false);
        return rows.OrderByDescending(p => p.MinQuantity).FirstOrDefault()?.UnitPrice;""", """        var rows = await prices.ListAsync(p => p.SupplierCatalogId == catalogId && p.MinQuantity <= quantity, cancellationToken).ConfigureAwait(false);
        return rows.Where(p => p.ValidFrom <= on && (p.ValidTo is null || p.ValidTo >= on)).OrderByDescending(p => p.MinQuantity).FirstOrDefault()?.UnitPrice;""")
rep("h_srm.py", """results.Add(new PriceCheckLineDto(line.Code, line.Description, quantity, invoiced, null, null, null, null, null, "unmatched"));""", """results.Add(new PriceCheckLineDto(line.Code, line.Description, quantity, invoiced, PurchaseOrderLineId: null, OrderedUnitPrice: null, ListUnitPrice: null, VarianceAmount: null, VariancePercent: null, "unmatched"));""")
rep("h_srm.py", """            nodes[key] = new DocumentFlowNodeDto(key, "purchase_order", order.Id, order.Number, order.Status, order.Date, Math.Round(order.NetAmount, 2, MidpointRounding.AwayFromZero), order.Currency, order.SupplierId, null, IsAnchor(type, id, "purchase_order", order.Id));""", """            nodes[key] = new DocumentFlowNodeDto(key, "purchase_order", order.Id, order.Number, order.Status, order.Date, Money(order.NetAmount), order.Currency, order.SupplierId, RunId: null, IsAnchor(type, id, "purchase_order", order.Id));""")
rep("h_srm.py", """            nodes[key] = new DocumentFlowNodeDto(key, "goods_receipt", receipt.Id, receipt.Number, null, receipt.Date, null, null, null, null, IsAnchor(type, id, "goods_receipt", receipt.Id));""", """            nodes[key] = new DocumentFlowNodeDto(key, "goods_receipt", receipt.Id, receipt.Number, Status: null, receipt.Date, Amount: null, Currency: null, SupplierId: null, RunId: null, IsAnchor(type, id, "goods_receipt", receipt.Id));""")
rep("h_srm.py", """            nodes[key] = new DocumentFlowNodeDto(key, "supplier_invoice", invoice.Id, invoice.Number, invoice.Status, invoice.Date, invoice.Amount is { } amount ? Math.Round(amount, 2, MidpointRounding.AwayFromZero) : null, invoice.Currency, invoice.SupplierId, null, IsAnchor(type, id, "supplier_invoice", invoice.Id));""", """            nodes[key] = new DocumentFlowNodeDto(key, "supplier_invoice", invoice.Id, invoice.Number, invoice.Status, invoice.Date, invoice.Amount is { } amount ? Money(amount) : null, invoice.Currency, invoice.SupplierId, RunId: null, IsAnchor(type, id, "supplier_invoice", invoice.Id));""")
rep("h_srm.py", "var perOrder = rows.Orders.Select(o => OrderQuantities(o)).ToList();", "var perOrder = rows.Orders.Select(OrderQuantities).ToList();")
rep("h_srm.py", """    private static decimal Quantity(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);
""", """    private static decimal Quantity(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
""")
# list scorecards: rewrite the sorting
rep("h_srm.py", """var list = string.Equals(sort, "name", StringComparison.Ordinal)
    ? (descending ? rows.OrderByDescending(r => r.SupplierName, StringComparer.OrdinalIgnoreCase) : rows.OrderBy(r => r.SupplierName, StringComparer.OrdinalIgnoreCase)).ToList()
    : (descending
        ? rows.OrderBy(r => Value(r) is null).ThenByDescending(Value).ThenBy(r => r.SupplierName, StringComparer.OrdinalIgnoreCase)
        : rows.OrderBy(r => Value(r) is null).ThenBy(Value).ThenBy(r => r.SupplierName, StringComparer.OrdinalIgnoreCase)).ToList();""", """List<SupplierRatingDto> list;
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
""")
rep("h_srm.py", """         hdoc="the ratings filtered by name and tier, sorted and paged in memory like Laravel",
         usings=["System.Globalization", "FatturaFacile.Application.Sales.Documents"],""", """         hdoc="the ratings filtered by name and tier, sorted and paged in memory like Laravel",
         usings=["FatturaFacile.Application.Sales.Documents"],""")
rep("h_srm.py", """         hdoc="the invoice lines come from the request; without lines a supplier invoice XML is not read (see the known gaps)",
         usings=["FatturaFacile.Application.Buying.Abstractions", "FatturaFacile.Application.Sales.Documents", "FatturaFacile.Domain.Exceptions"],""", """         hdoc="the invoice lines come from the request; without lines a supplier invoice XML is not read (see the known gaps)",
         usings=["FatturaFacile.Application.Buying.Abstractions", "FatturaFacile.Application.Sales.Documents"],""")

# ---- mapping profile, query rules, registration using
mp = "C:/Users/david/source/repos/FatturaFacile.Api.w2/FatturaFacile.Application/Mapping/BuyingMappingProfile.cs"
t = open(mp, encoding="utf-8").read()
t = t.replace("s.ExpiresAt != null && s.ExpiresAt.Value < DateOnly.FromDateTime(DateTime.UtcNow)", "s.ExpiresAt < DateOnly.FromDateTime(DateTime.UtcNow)")
open(mp, "w", encoding="utf-8", newline="\n").write(t)
qp = "C:/Users/david/source/repos/FatturaFacile.Api.w2/FatturaFacile.Application/Buying/BuyingQueryRules.cs"
t = open(qp, encoding="utf-8").read()
t = t.replace("using FatturaFacile.Application.Sales.BoundedContext;\n", "")
open(qp, "w", encoding="utf-8", newline="\n").write(t)
lp = "C:/Users/david/source/repos/FatturaFacile.Api.w2/FatturaFacile.Application/ApplicationLayerRegistration.cs"
t = open(lp, encoding="utf-8").read()
if "using FatturaFacile.Application.Buying;" not in t:
    t = t.replace("using FatturaFacile.Application.Behaviors;", "using FatturaFacile.Application.Behaviors;\nusing FatturaFacile.Application.Buying;", 1)
open(lp, "w", encoding="utf-8", newline="\n").write(t)
print("ok")
