DATE_RULES = """
this.OptionalDateText(q => q.From, "from");
this.OptionalDateText(q => q.To, "to");
_ = RuleFor(q => q.To)
    .Must((q, to) => BuyingQueryRules.ReadDate(to) is not { } end || BuyingQueryRules.ReadDate(q.From) is not { } start || end >= start)
    .WithMessage("The to field must be a date after or equal to from.")
    .OverridePropertyName("to");
"""

CLASSES = [
    dict(name="ExpiredQualificationsDto", ns="Qualification", doc="The result of the expiry of the supplier qualifications.",
         record="/// <param name=\"Expired\">The number of suppliers whose qualification expired.</param>\npublic sealed record ExpiredQualificationsDto(int Expired);\n"),
    dict(name="SupplierEvaluationListing", ns="Qualification", doc="The columns of the supplier evaluation list that the grid protocol can filter and sort.", static=True,
         usings=["FatturaFacile.Application.Grid", "FatturaFacile.Domain.Buying"],
         body="""
    /// <summary>
    /// Gets the columns of the supplier evaluation list.
    /// </summary>
    public static GridColumnMap<SupplierEvaluation> Columns { get; } = new GridColumnMap<SupplierEvaluation>()
        .Add("id", e => e.Id)
        .Add("supplier_id", e => e.SupplierId)
        .Add("evaluation_period_start", e => e.EvaluationPeriodStart)
        .Add("evaluation_period_end", e => e.EvaluationPeriodEnd)
        .Add("on_time_delivery_rate", e => e.OnTimeDeliveryRate)
        .Add("quality_acceptance_rate", e => e.QualityAcceptanceRate)
        .Add("price_competitiveness_score", e => e.PriceCompetitivenessScore)
        .Add("overall_rating", e => e.OverallRating)
        .Add("is_approved_vendor", e => e.IsApprovedVendor)
        .Add("created_at", e => e.CreatedAt);
"""),
    dict(name="SupplierQualificationService", ns="Qualification", doc="The qualification rules of the suppliers (Laravel \"SupplierQualificationService\"): the status change, the mandatory documents and the expiry.",
         usings=["FatturaFacile.Application.Sales.Documents", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<Supplier>", "suppliers"), ("IRepository<SupplierDocument>", "documents"), ("ITenantCalendar", "calendar"), ("IUnitOfWork", "unitOfWork")],
         body="""
    private const string ExpiredDocumentMessage = "A mandatory qualification document is expired: renew it before qualifying the supplier.";

    /// <summary>
    /// Sets the qualification status of a supplier; a status that allows orders is refused while a mandatory document is expired.
    /// </summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="status">The new status.</param>
    /// <param name="reviewDate">The next review date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the supplier is saved.</returns>
    public Task SetStatusAsync(Supplier supplier, string status, DateOnly? reviewDate, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        return SetStatusCoreAsync(supplier, status, reviewDate, cancellationToken);
    }

    /// <summary>
    /// Lists the expired mandatory documents of a supplier.
    /// </summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The expired mandatory documents.</returns>
    public async Task<IReadOnlyList<SupplierDocument>> ExpiredMandatoryDocumentsAsync(Guid supplierId, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return await documents.ListAsync(d => d.SupplierId == supplierId && d.IsMandatory && d.ExpiresAt != null && d.ExpiresAt < today, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the documents that expire within a number of days (the expired ones included), the earliest first.
    /// </summary>
    /// <param name="withinDays">The number of days.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The documents.</returns>
    public async Task<IReadOnlyList<SupplierDocument>> ExpiringDocumentsAsync(int withinDays, CancellationToken cancellationToken)
    {
        var limit = (await calendar.TodayAsync(cancellationToken).ConfigureAwait(false)).AddDays(withinDays);
        var rows = await documents.ListAsync(d => d.ExpiresAt != null && d.ExpiresAt <= limit, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(d => d.ExpiresAt).ThenBy(d => d.Id)];
    }

    /// <summary>
    /// Expires the qualification of every supplier that can order and has an expired mandatory document.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of suppliers that expired.</returns>
    public async Task<int> ExpireQualificationsAsync(CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var expiredDocuments = await documents.ListAsync(d => d.IsMandatory && d.ExpiresAt != null && d.ExpiresAt < today, cancellationToken).ConfigureAwait(false);
        var supplierIds = expiredDocuments.Select(d => d.SupplierId).Distinct().ToList();
        var candidates = await suppliers.ListAsync(
            s => supplierIds.Contains(s.Id)
                && (s.QualificationStatus == SupplierQualificationStatuses.Qualified
                    || s.QualificationStatus == SupplierQualificationStatuses.Conditional
                    || s.QualificationStatus == SupplierQualificationStatuses.Preferred),
            cancellationToken).ConfigureAwait(false);
        foreach (var supplier in candidates)
        {
            supplier.QualificationStatus = SupplierQualificationStatuses.Expired;
            suppliers.Update(supplier);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return candidates.Count;
    }

    private async Task SetStatusCoreAsync(Supplier supplier, string status, DateOnly? reviewDate, CancellationToken cancellationToken)
    {
        if (SupplierQualificationStatuses.CanOrder(status)
            && (await ExpiredMandatoryDocumentsAsync(supplier.Id, cancellationToken).ConfigureAwait(false)).Count > 0)
        {
            throw BuyingFieldErrors.Invalid("qualification_status", ExpiredDocumentMessage);
        }

        supplier.QualificationStatus = status;
        if (SupplierQualificationStatuses.CanOrder(status))
        {
            supplier.QualifiedAt = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        }

        supplier.QualificationReviewDate = reviewDate;
        suppliers.Update(supplier);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
"""),
    dict(name="SupplierPerformanceService", ns="Qualification", doc="Computes the performance metrics of a supplier over a period from its receipts and orders (Laravel \"SupplierPerformanceService\").",
         usings=["FatturaFacile.Application.Buying.Abstractions", "FatturaFacile.Domain.Buying"],
         deps=[("IBuyingFigures", "figures")],
         body="""
    private static readonly string[] NotCommittedStatuses = ["draft", "cancelled", "rejected"];

    /// <summary>
    /// Computes the on-time delivery rate, the quality acceptance rate, the price competitiveness and their average.
    /// </summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The metrics; a metric without data is null.</returns>
    public Task<SupplierPerformanceDto> MetricsAsync(Supplier supplier, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        return MetricsCoreAsync(supplier, from, to, cancellationToken);
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private async Task<SupplierPerformanceDto> MetricsCoreAsync(Supplier supplier, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var receiptLines = await figures.ReceiptLinesAsync(supplier.Id, from, to, cancellationToken).ConfigureAwait(false);
        var onTime = receiptLines.Count(l => l.ExpectedDate is null || l.ReceivedDate <= l.ExpectedDate);
        var received = receiptLines.Sum(l => l.QuantityReceived);
        var good = receiptLines.Sum(l => Math.Max(0m, l.QuantityKept - l.QuantityReturned));
        var orders = await figures.OrdersAsync(from, to, supplier.Id, contractId: null, cancellationToken).ConfigureAwait(false);
        var orderLines = orders
            .Where(o => !NotCommittedStatuses.Contains(o.Status, StringComparer.Ordinal))
            .SelectMany(o => o.Lines)
            .Where(l => l.ListUnitPrice is not null)
            .ToList();
        var atList = orderLines.Sum(l => l.QuantityOrdered * l.ListUnitPrice!.Value);
        var atOrder = orderLines.Sum(l => l.QuantityOrdered * l.UnitPrice);
        decimal? punctuality = receiptLines.Count > 0 ? Round(onTime * 100m / receiptLines.Count) : null;
        decimal? quality = received > 0m ? Round(good * 100m / received) : null;
        decimal? price = atOrder > 0m ? Math.Min(100m, Round(atList * 100m / atOrder)) : null;
        var available = new[] { punctuality, quality, price }.Where(v => v is not null).Select(v => v!.Value).ToList();
        decimal? overall = available.Count == 0 ? null : Round(available.Sum() / available.Count);
        return new SupplierPerformanceDto(punctuality, quality, price, overall, overall is { } score ? BuyingRatings.FromScore(score) : null, receiptLines.Count, orderLines.Count);
    }
"""),
    dict(name="SupplierEvaluationFigures", ns="Qualification", doc="The figures of a supplier evaluation to record.",
         record="/// <param name=\"PeriodStart\">The first day of the period.</param>\n/// <param name=\"PeriodEnd\">The last day of the period.</param>\n/// <param name=\"OnTimeDeliveryRate\">The on-time delivery rate.</param>\n/// <param name=\"QualityAcceptanceRate\">The quality acceptance rate.</param>\n/// <param name=\"PriceCompetitivenessScore\">The price competitiveness score.</param>\n/// <param name=\"OverallRating\">The overall rating.</param>\n/// <param name=\"IsApprovedVendor\">Whether the supplier stays on the approved vendor list.</param>\n/// <param name=\"Comments\">The comments.</param>\npublic sealed record SupplierEvaluationFigures(DateOnly PeriodStart, DateOnly PeriodEnd, decimal OnTimeDeliveryRate, decimal QualityAcceptanceRate, decimal PriceCompetitivenessScore, string OverallRating, bool IsApprovedVendor, string? Comments);\n"),
    dict(name="SupplierEvaluationRecorder", ns="Qualification", doc="Records a supplier evaluation and carries its rating and approved vendor flag to the supplier (Laravel \"SupplierEvaluationService::recordEvaluation\").",
         usings=["FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<SupplierEvaluation>", "evaluations"), ("IRepository<Supplier>", "suppliers"), ("IUnitOfWork", "unitOfWork")],
         body="""
    /// <summary>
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
"""),
    dict(name="SupplierScorecardService", ns="Qualification", doc="Generates the quarterly scorecard of a supplier from its orders and receipts (Laravel \"SupplierEvaluationService::generateQuarterlyScorecard\").",
         usings=["System.Globalization", "FatturaFacile.Application.Buying.Abstractions", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Repositories"],
         deps=[("IBuyingFigures", "figures"), ("IRepository<SupplierScorecard>", "scorecards"), ("IUnitOfWork", "unitOfWork")],
         body="""
    /// <summary>
    /// Creates or refreshes the scorecard of a supplier for a quarter: the on-time-in-full percentage is the share of the orders of the
    /// quarter whose first receipt is not after the expected delivery date, and the risk level follows from it.
    /// </summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="year">The year.</param>
    /// <param name="quarter">The quarter (1 to 4).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The scorecard.</returns>
    public Task<SupplierScorecard> GenerateAsync(Supplier supplier, int year, int quarter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        return GenerateCoreAsync(supplier, year, quarter, cancellationToken);
    }

    private static string RiskOf(decimal otif)
    {
        return otif switch
        {
            < 80m => "high",
            < 95m => "medium",
            _ => "low",
        };
    }

    private async Task<SupplierScorecard> GenerateCoreAsync(Supplier supplier, int year, int quarter, CancellationToken cancellationToken)
    {
        var firstMonth = ((Math.Clamp(quarter, 1, 4) - 1) * 3) + 1;
        var start = new DateOnly(year, firstMonth, 1);
        var end = start.AddMonths(3).AddDays(-1);
        var orders = await figures.OrdersAsync(start, end, supplier.Id, contractId: null, cancellationToken).ConfigureAwait(false);
        var receipts = await figures.ReceiptLinesAsync(supplier.Id, DateOnly.MinValue, DateOnly.MaxValue, cancellationToken).ConfigureAwait(false);
        var firstReceipt = receipts.Count == 0 ? (DateOnly?)null : receipts.Min(r => r.ReceivedDate);
        var onTimeOrders = orders.Count(o => firstReceipt is { } received && (o.ExpectedDeliveryDate is null || received <= o.ExpectedDeliveryDate));
        var otif = orders.Count > 0 ? onTimeOrders * 100m / orders.Count : 100m;
        var risk = RiskOf(otif);
        var existing = (await scorecards.ListAsync(s => s.SupplierId == supplier.Id && s.Year == year && s.Quarter == quarter, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var card = existing ?? new SupplierScorecard { SupplierId = supplier.Id, Year = year, Quarter = quarter };
        card.OtifPercentage = Math.Round(otif, 2, MidpointRounding.AwayFromZero);
        card.RiskLevel = risk;
        card.IsAvlActive = supplier.IsApprovedVendor;
        card.ScorecardData = string.Create(
            CultureInfo.InvariantCulture,
            $"{{\\"total_orders\\":{orders.Count},\\"on_time_orders\\":{onTimeOrders},\\"period_start\\":\\"{start:yyyy-MM-dd}\\",\\"period_end\\":\\"{end:yyyy-MM-dd}\\"}}");
        if (existing is null)
        {
            card.AssignTenant(supplier.TenantId);
            await scorecards.AddAsync(card, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            scorecards.Update(card);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return card;
    }
"""),
]

SPECS = [
    dict(name="UpdateSupplierQualification", ns="Qualification", kind="cmd-existing", result="SupplierDto", hdoc="sets the tolerances and the qualification status of a supplier",
         usings=["AutoMapper", "FatturaFacile.Application.Buying.Suppliers", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<Supplier>", "suppliers"), ("SupplierQualificationService", "qualification"), ("IMapper", "mapper")],
         body="""
var supplier = await suppliers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
    ?? throw EntityNotFoundException.For(nameof(Supplier), request.Id);
if (request.OverReceiptTolerancePercent.HasValue)
{
    supplier.OverReceiptTolerancePercent = request.OverReceiptTolerancePercent.Value is { } over ? Math.Round(over, 2, MidpointRounding.AwayFromZero) : null;
}

if (request.PriceTolerancePercent.HasValue)
{
    supplier.PriceTolerancePercent = request.PriceTolerancePercent.Value is { } price ? Math.Round(price, 2, MidpointRounding.AwayFromZero) : null;
}

await qualification.SetStatusAsync(supplier, request.QualificationStatus.Value!, request.ReviewDate.Value, cancellationToken).ConfigureAwait(false);
return mapper.Map<SupplierDto>(supplier);
"""),
    dict(name="ListSupplierDocuments", ns="Qualification", kind="query", result="IReadOnlyList<SupplierDocumentDto>", doc="Lists the qualification documents of a supplier, the earliest expiry first (\"GET /api/v1/procurement/suppliers/{id}/documents\").", params=["Guid Id"],
         usings=["AutoMapper", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<Supplier>", "suppliers"), ("IRepository<SupplierDocument>", "documents"), ("IMapper", "mapper")],
         body="""
if (!await suppliers.AnyAsync(s => s.Id == request.Id, cancellationToken).ConfigureAwait(false))
{
    throw EntityNotFoundException.For(nameof(Supplier), request.Id);
}

var rows = await documents.ListAsync(d => d.SupplierId == request.Id, cancellationToken).ConfigureAwait(false);
var ordered = rows.OrderBy(d => d.ExpiresAt is null).ThenBy(d => d.ExpiresAt).ThenBy(d => d.Id).ToList();
return mapper.Map<IReadOnlyList<SupplierDocumentDto>>(ordered);
"""),
    dict(name="AddSupplierDocument", ns="Qualification", kind="cmd-existing", result="SupplierDocumentDto", hdoc="records a qualification document of a supplier",
         usings=["AutoMapper", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<Supplier>", "suppliers"), ("IRepository<SupplierDocument>", "documents"), ("IUnitOfWork", "unitOfWork"), ("IMapper", "mapper")],
         body="""
var supplier = await suppliers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
    ?? throw EntityNotFoundException.For(nameof(Supplier), request.Id);
var document = new SupplierDocument
{
    SupplierId = supplier.Id,
    DocumentType = request.DocumentType.Value!.Trim(),
    Reference = request.Reference.Value,
    IssuedAt = request.IssuedAt.Value,
    ExpiresAt = request.ExpiresAt.Value,
    IsMandatory = request.IsMandatory.Value ?? false,
    AttachmentId = request.AttachmentId.Value,
    Notes = request.Notes.Value,
};
document.AssignTenant(supplier.TenantId);
await documents.AddAsync(document, cancellationToken).ConfigureAwait(false);
_ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
return mapper.Map<SupplierDocumentDto>(document);
"""),
    dict(name="DeleteSupplierDocument", ns="Qualification", kind="command", result="Unit", doc="Deletes a supplier document (\"DELETE /api/v1/procurement/supplier-documents/{id}\").", params=["Guid Id"], req_usings=["MediatR"],
         usings=["FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<SupplierDocument>", "documents"), ("IUnitOfWork", "unitOfWork")],
         body="""
var document = await documents.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
    ?? throw EntityNotFoundException.For(nameof(SupplierDocument), request.Id);
documents.Remove(document);
_ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
return Unit.Value;
"""),
    dict(name="ListExpiringDocuments", ns="Qualification", kind="query", result="IReadOnlyList<SupplierDocumentDto>", doc="Lists the supplier documents that expire within a number of days (\"GET /api/v1/procurement/supplier-documents/expiring\").", params=["string? Days"],
         rules="""
this.OptionalIntegerText(q => q.Days, "days", 0, 365);
""", hdoc="thirty days when none is given",
         usings=["AutoMapper"],
         deps=[("SupplierQualificationService", "qualification"), ("IMapper", "mapper")],
         body="""
var rows = await qualification.ExpiringDocumentsAsync(BuyingQueryRules.ReadInteger(request.Days) ?? 30, cancellationToken).ConfigureAwait(false);
return mapper.Map<IReadOnlyList<SupplierDocumentDto>>(rows);
"""),
    dict(name="ExpireSupplierQualifications", ns="Qualification", kind="command", result="ExpiredQualificationsDto", doc="Expires the qualification of the suppliers with an expired mandatory document (\"POST /api/v1/procurement/supplier-qualifications/expire\").",
         deps=[("SupplierQualificationService", "qualification")],
         body="""
var expired = await qualification.ExpireQualificationsAsync(cancellationToken).ConfigureAwait(false);
return new ExpiredQualificationsDto(expired);
"""),
    dict(name="GetSupplierPerformance", ns="Qualification", kind="query", result="SupplierPerformanceDto", doc="Computes the performance metrics of a supplier (\"GET /api/v1/procurement/suppliers/{id}/performance\").", params=["Guid Id", "string? From", "string? To"],
         rules=DATE_RULES, hdoc="the period defaults to the current year until today",
         usings=["FatturaFacile.Application.Sales.Documents", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<Supplier>", "suppliers"), ("SupplierPerformanceService", "performance"), ("ITenantCalendar", "calendar")],
         body="""
var supplier = await suppliers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
    ?? throw EntityNotFoundException.For(nameof(Supplier), request.Id);
var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
var from = BuyingQueryRules.ReadDate(request.From) ?? new DateOnly(today.Year, 1, 1);
var to = BuyingQueryRules.ReadDate(request.To) ?? today;
return await performance.MetricsAsync(supplier, from, to, cancellationToken).ConfigureAwait(false);
"""),
    dict(name="ComputeSupplierEvaluation", ns="Qualification", kind="cmd-existing", result="ComputedEvaluationDto", hdoc="computes the metrics of the period and records them as an evaluation of the supplier",
         usings=["FatturaFacile.Application.Abstractions", "FatturaFacile.Application.Sales.Documents", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<Supplier>", "suppliers"), ("SupplierPerformanceService", "performance"), ("SupplierEvaluationRecorder", "recorder"), ("ICurrentUserService", "currentUser"), ("ITenantCalendar", "calendar")],
         body="""
var supplier = await suppliers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
    ?? throw EntityNotFoundException.For(nameof(Supplier), request.Id);
var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
var from = request.From.Value ?? new DateOnly(today.Year, 1, 1);
var to = request.To.Value ?? today;
var metrics = await performance.MetricsAsync(supplier, from, to, cancellationToken).ConfigureAwait(false);
var figures = new SupplierEvaluationFigures(
    from,
    to,
    metrics.OnTimeDeliveryRate ?? 100m,
    metrics.QualityAcceptanceRate ?? 100m,
    metrics.PriceCompetitivenessScore ?? 100m,
    metrics.OverallRating ?? BuyingRatings.A,
    supplier.IsApprovedVendor,
    request.Comments.Value);
var evaluation = await recorder.RecordAsync(supplier, figures, currentUser.UserId ?? Guid.Empty, cancellationToken).ConfigureAwait(false);
return new ComputedEvaluationDto(
    evaluation.Id,
    evaluation.SupplierId,
    from,
    to,
    evaluation.OnTimeDeliveryRate,
    evaluation.QualityAcceptanceRate,
    evaluation.PriceCompetitivenessScore,
    evaluation.OverallRating);
"""),
    dict(name="ListSupplierEvaluations", ns="Qualification", kind="query", result="GridResult<SupplierEvaluationDto>", doc="Lists the supplier evaluations, the latest period first (\"GET /api/v1/procurement/evaluations\").", params=["GridRequest Grid", "Guid? SupplierId"], req_usings=["FatturaFacile.Application.Grid"],
         usings=["AutoMapper", "AutoMapper.QueryableExtensions", "FatturaFacile.Application.Grid", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<SupplierEvaluation>", "evaluations"), ("IGridQuery", "gridQuery"), ("IMapper", "mapper")],
         body="""
var query = evaluations.Query();
if (request.SupplierId is { } supplierId)
{
    query = query.Where(e => e.SupplierId == supplierId);
}

return await gridQuery.ExecuteAsync(
    query.OrderByDescending(e => e.EvaluationPeriodEnd).ThenBy(e => e.Id),
    SupplierEvaluationListing.Columns,
    request.Grid,
    rows => rows.ProjectTo<SupplierEvaluationDto>(mapper.ConfigurationProvider),
    cancellationToken).ConfigureAwait(false);
"""),
    dict(name="CreateSupplierEvaluation", ns="Qualification", kind="cmd-existing", result="SupplierEvaluationDto", hdoc="records a manual evaluation of a supplier and carries its rating to the supplier",
         usings=["AutoMapper", "FatturaFacile.Application.Abstractions", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<Supplier>", "suppliers"), ("SupplierEvaluationRecorder", "recorder"), ("ICurrentUserService", "currentUser"), ("IMapper", "mapper")],
         body="""
var supplier = await suppliers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
    ?? throw EntityNotFoundException.For(nameof(Supplier), request.Id);
var figures = new SupplierEvaluationFigures(
    request.EvaluationPeriodStart.Value!.Value,
    request.EvaluationPeriodEnd.Value!.Value,
    request.OnTimeDeliveryRate.Value!.Value,
    request.QualityAcceptanceRate.Value!.Value,
    request.PriceCompetitivenessScore.Value!.Value,
    request.OverallRating.Value!,
    request.IsApprovedVendor.Value!.Value,
    request.Comments.Value);
var evaluation = await recorder.RecordAsync(supplier, figures, currentUser.UserId ?? Guid.Empty, cancellationToken).ConfigureAwait(false);
return mapper.Map<SupplierEvaluationDto>(evaluation);
"""),
    dict(name="GetSupplierScorecard", ns="Qualification", kind="query", result="SupplierScorecardDto", doc="Generates the quarterly scorecard of a supplier (\"GET /api/v1/procurement/suppliers/{id}/scorecard\").", params=["Guid Id", "string? Year", "string? Quarter"],
         rules="""
this.OptionalIntegerText(q => q.Year, "year", 2000, 2100);
this.OptionalIntegerText(q => q.Quarter, "quarter", 1, 4);
""", hdoc="the current quarter when none is given",
         usings=["AutoMapper", "FatturaFacile.Application.Sales.Documents", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<Supplier>", "suppliers"), ("SupplierScorecardService", "service"), ("ITenantCalendar", "calendar"), ("IMapper", "mapper")],
         body="""
var supplier = await suppliers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
    ?? throw EntityNotFoundException.For(nameof(Supplier), request.Id);
var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
var year = BuyingQueryRules.ReadInteger(request.Year) ?? today.Year;
var quarter = BuyingQueryRules.ReadInteger(request.Quarter) ?? (((today.Month - 1) / 3) + 1);
var card = await service.GenerateAsync(supplier, year, quarter, cancellationToken).ConfigureAwait(false);
return mapper.Map<SupplierScorecardDto>(card);
"""),
]
