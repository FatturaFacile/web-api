TIER_INPUT = dict(name="ApprovalTierInput", ns="Approvals", doc="A tier of an approval matrix request.",
                  record="/// <param name=\"TierLevel\">The level of the tier (1 to 20).</param>\n/// <param name=\"ApproverType\">The approver type: role or user.</param>\n/// <param name=\"ApproverValue\">The role or the user.</param>\n/// <param name=\"ThresholdMin\">The lowest amount of the tier.</param>\n/// <param name=\"ThresholdMax\">The highest amount of the tier.</param>\n/// <param name=\"Currency\">The currency of the thresholds.</param>\npublic sealed record ApprovalTierInput(int? TierLevel, string? ApproverType, string? ApproverValue, decimal? ThresholdMin, decimal? ThresholdMax, string? Currency);\n")

CLASSES = [
    TIER_INPUT,
    dict(name="ApprovalTierRules", ns="Approvals", static=True, doc="The Laravel validation rules of the tiers of an approval matrix request, shared by the procurement and the supplier invoice matrices.",
         usings=["System.Globalization", "FatturaFacile.Application.Sales.BoundedContext", "FluentValidation"],
         body="""
    private static readonly string[] ApproverTypes = ["role", "user"];

    /// <summary>
    /// Checks the tiers of a request.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="tiers">The tiers.</param>
    /// <param name="context">The validation context.</param>
    /// <param name="withCurrency">Whether a tier carries a currency (procurement matrices).</param>
    public static void Check<T>(IReadOnlyList<ApprovalTierInput>? tiers, ValidationContext<T> context, bool withCurrency)
    {
        ArgumentNullException.ThrowIfNull(context);
        for (var index = 0; index < (tiers?.Count ?? 0); index++)
        {
            var key = "tiers." + index.ToString(CultureInfo.InvariantCulture);
            var tier = tiers![index];
            if (tier.TierLevel is not { } level)
            {
                context.AddFailure(key + ".tier_level", SbcRules.Required(key + ".tier_level"));
            }
            else if (level is < 1 or > 20)
            {
                context.AddFailure(key + ".tier_level", SbcRules.AtLeast(key + ".tier_level", "1"));
            }

            if (string.IsNullOrEmpty(tier.ApproverType))
            {
                context.AddFailure(key + ".approver_type", SbcRules.Required(key + ".approver_type"));
            }
            else if (!ApproverTypes.Contains(tier.ApproverType, StringComparer.Ordinal))
            {
                context.AddFailure(key + ".approver_type", SbcRules.Selected(key + ".approver_type"));
            }

            if (string.IsNullOrEmpty(tier.ApproverValue))
            {
                context.AddFailure(key + ".approver_value", SbcRules.Required(key + ".approver_value"));
            }
            else if (tier.ApproverValue.Length > 255)
            {
                context.AddFailure(key + ".approver_value", SbcRules.TooLong(key + ".approver_value", 255));
            }

            if (tier.ThresholdMin is < 0m)
            {
                context.AddFailure(key + ".threshold_min", SbcRules.AtLeast(key + ".threshold_min", "0"));
            }

            if (tier.ThresholdMax is < 0m)
            {
                context.AddFailure(key + ".threshold_max", SbcRules.AtLeast(key + ".threshold_max", "0"));
            }

            if (withCurrency && tier.Currency is { } currency && (currency.Length != 3 || !currency.All(char.IsAsciiLetter)))
            {
                context.AddFailure(key + ".currency", SbcRules.ExactSize(key + ".currency", 3));
            }
        }
    }
"""),
    dict(name="ApprovalMatrixService", ns="Approvals", doc="Creates, lists and deactivates the approval matrices of the procurement documents and of the supplier invoices (Laravel \"ProcurementApprovalService::createMatrix\" and \"PassiveInvoiceApprovalService::createMatrix\").",
         usings=["AutoMapper", "FatturaFacile.Application.Abstractions", "FatturaFacile.Application.Exceptions", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Platform", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<ApprovalMatrix>", "matrices"), ("IRepository<ApprovalMatrixRule>", "rules"), ("IRepository<ApprovalMatrixTier>", "tiers"), ("IRepository<TenantMembership>", "memberships"),
               ("ITenantProvider", "tenants"), ("IUnitOfWork", "unitOfWork"), ("IMapper", "mapper")],
         body="""
    /// <summary>
    /// Checks that every tier whose approver is a user names a member of the active tenant.
    /// </summary>
    /// <param name="requested">The tiers of the request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the approvers are valid.</returns>
    /// <exception cref="RequestValidationException">An approver is not a member of the tenant.</exception>
    public Task EnsureApproversAsync(IReadOnlyList<ApprovalTierInput> requested, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requested);
        return EnsureApproversCoreAsync(requested, cancellationToken);
    }

    /// <summary>
    /// Creates an active matrix with its cost center rule and its tiers.
    /// </summary>
    /// <param name="spec">The matrix to create.</param>
    /// <param name="requested">The tiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matrix.</returns>
    public Task<ApprovalMatrix> CreateAsync(NewApprovalMatrix spec, IReadOnlyList<ApprovalTierInput> requested, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(spec);
        ArgumentNullException.ThrowIfNull(requested);
        return CreateCoreAsync(spec, requested, cancellationToken);
    }

    /// <summary>
    /// Lists the active matrices of some document types by name.
    /// </summary>
    /// <param name="targets">The document types.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matrices.</returns>
    public Task<IReadOnlyList<ApprovalMatrix>> ActiveAsync(IReadOnlyCollection<string> targets, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(targets);
        return ActiveCoreAsync(targets, cancellationToken);
    }

    /// <summary>
    /// Finds a matrix of some document types, active or not.
    /// </summary>
    /// <param name="id">The matrix identifier.</param>
    /// <param name="targets">The document types.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matrix.</returns>
    /// <exception cref="EntityNotFoundException">There is no such matrix.</exception>
    public Task<ApprovalMatrix> FindAsync(Guid id, IReadOnlyCollection<string> targets, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(targets);
        return FindCoreAsync(id, targets, cancellationToken);
    }

    /// <summary>
    /// Deactivates a matrix, and removes it when asked.
    /// </summary>
    /// <param name="matrix">The matrix.</param>
    /// <param name="remove">Whether the matrix is also soft-deleted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the matrix is saved.</returns>
    public Task DeactivateAsync(ApprovalMatrix matrix, bool remove, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        return DeactivateCoreAsync(matrix, remove, cancellationToken);
    }

    /// <summary>
    /// Builds the response of a procurement matrix.
    /// </summary>
    /// <param name="matrix">The matrix.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    public Task<ProcurementApprovalMatrixDto> PresentProcurementAsync(ApprovalMatrix matrix, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        return PresentProcurementCoreAsync(matrix, cancellationToken);
    }

    /// <summary>
    /// Builds the response of a supplier invoice matrix.
    /// </summary>
    /// <param name="matrix">The matrix.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    public Task<InvoiceApprovalMatrixDto> PresentInvoiceAsync(ApprovalMatrix matrix, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        return PresentInvoiceCoreAsync(matrix, cancellationToken);
    }

    /// <summary>
    /// Finds the tiers of the active supplier invoice matrices that apply to an invoice amount and cost center.
    /// </summary>
    /// <param name="amount">The invoice amount.</param>
    /// <param name="costCenterId">The cost center of the invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The applicable tiers, the lowest level first.</returns>
    public async Task<IReadOnlyList<ApprovalMatrixTier>> InvoiceTiersForAsync(decimal amount, Guid? costCenterId, CancellationToken cancellationToken)
    {
        var active = await ActiveCoreAsync([ApprovalTargets.PassiveInvoice], cancellationToken).ConfigureAwait(false);
        var applicable = new List<ApprovalMatrixTier>();
        foreach (var matrix in active)
        {
            var limited = await CostCenterOfAsync(matrix, cancellationToken).ConfigureAwait(false);
            if (limited is not null && limited != costCenterId)
            {
                continue;
            }

            var rows = await tiers.ListAsync(t => t.ApprovalMatrixId == matrix.Id, cancellationToken).ConfigureAwait(false);
            applicable.AddRange(rows.Where(t => Covers(t, amount)));
        }

        return [.. applicable.OrderBy(t => t.TierLevel)];
    }

    private static bool Covers(ApprovalMatrixTier tier, decimal amount) => AboveMinimum(tier, amount) && BelowMaximum(tier, amount);

    private static bool AboveMinimum(ApprovalMatrixTier tier, decimal amount) =>
        tier.ThresholdMin is not { } min || (tier.ThresholdMinInclusive ? amount >= min : amount > min);

    private static bool BelowMaximum(ApprovalMatrixTier tier, decimal amount) => tier.ThresholdMax is not { } max || amount <= max;

    private async Task EnsureApproversCoreAsync(IReadOnlyList<ApprovalTierInput> requested, CancellationToken cancellationToken)
    {
        for (var index = 0; index < requested.Count; index++)
        {
            var tier = requested[index];
            if (!string.Equals(tier.ApproverType, "user", StringComparison.Ordinal))
            {
                continue;
            }

            var tenantId = tenants.TenantId;
            var isMember = Guid.TryParse(tier.ApproverValue, out var userId)
                && await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
            if (!isMember)
            {
                throw BuyingFieldErrors.Invalid("tiers." + index.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".approver_value", "This user is not a member of the company.");
            }
        }
    }

    private async Task<ApprovalMatrix> CreateCoreAsync(NewApprovalMatrix spec, IReadOnlyList<ApprovalTierInput> requested, CancellationToken cancellationToken)
    {
        var matrix = new ApprovalMatrix { Code = spec.CodePrefix + "-" + Guid.CreateVersion7().ToString("D"), Name = spec.Name.Trim(), TargetEntityType = spec.Target, IsActive = true };
        matrix.AssignTenant(tenants.TenantId);
        await matrices.AddAsync(matrix, cancellationToken).ConfigureAwait(false);
        if (spec.CostCenterId is { } costCenter)
        {
            var rule = new ApprovalMatrixRule { ApprovalMatrixId = matrix.Id, FieldName = "cost_center_id", Operator = "=", ValueString = costCenter.ToString("D"), CostCenterId = costCenter };
            rule.AssignTenant(tenants.TenantId);
            await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        }

        foreach (var tier in requested)
        {
            var row = new ApprovalMatrixTier
            {
                ApprovalMatrixId = matrix.Id,
                TierLevel = tier.TierLevel!.Value,
                ApproverType = tier.ApproverType!,
                ApproverValue = tier.ApproverValue!,
                ApprovalType = "and_parallel",
                ThresholdMin = tier.ThresholdMin,
                ThresholdMax = tier.ThresholdMax,
                Currency = string.IsNullOrWhiteSpace(tier.Currency) ? spec.DefaultCurrency : tier.Currency.Trim().ToUpperInvariant(),
            };
            row.AssignTenant(tenants.TenantId);
            await tiers.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return matrix;
    }

    private async Task<IReadOnlyList<ApprovalMatrix>> ActiveCoreAsync(IReadOnlyCollection<string> targets, CancellationToken cancellationToken)
    {
        var rows = await matrices.ListAsync(m => m.IsActive && targets.Contains(m.TargetEntityType), cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(m => m.Name, StringComparer.Ordinal).ThenBy(m => m.Id)];
    }

    private async Task<ApprovalMatrix> FindCoreAsync(Guid id, IReadOnlyCollection<string> targets, CancellationToken cancellationToken)
    {
        var matrix = await matrices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return matrix is not null && targets.Contains(matrix.TargetEntityType, StringComparer.Ordinal) ? matrix : throw EntityNotFoundException.For(nameof(ApprovalMatrix), id);
    }

    private async Task DeactivateCoreAsync(ApprovalMatrix matrix, bool remove, CancellationToken cancellationToken)
    {
        matrix.IsActive = false;
        if (remove)
        {
            matrices.Remove(matrix);
        }
        else
        {
            matrices.Update(matrix);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<ProcurementApprovalMatrixDto> PresentProcurementCoreAsync(ApprovalMatrix matrix, CancellationToken cancellationToken)
    {
        var rows = await tiers.ListAsync(t => t.ApprovalMatrixId == matrix.Id, cancellationToken).ConfigureAwait(false);
        var target = ApprovalTargets.ProcurementKeys.FirstOrDefault(p => string.Equals(p.Value, matrix.TargetEntityType, StringComparison.Ordinal)).Key;
        return new ProcurementApprovalMatrixDto(
            matrix.Id,
            matrix.Name,
            target,
            matrix.IsActive,
            await CostCenterOfAsync(matrix, cancellationToken).ConfigureAwait(false),
            [.. rows.OrderBy(t => t.TierLevel).Select(mapper.Map<ApprovalTierDto>)]);
    }

    private async Task<InvoiceApprovalMatrixDto> PresentInvoiceCoreAsync(ApprovalMatrix matrix, CancellationToken cancellationToken)
    {
        var rows = await tiers.ListAsync(t => t.ApprovalMatrixId == matrix.Id, cancellationToken).ConfigureAwait(false);
        return new InvoiceApprovalMatrixDto(
            matrix.Id,
            matrix.Name,
            matrix.IsActive,
            await CostCenterOfAsync(matrix, cancellationToken).ConfigureAwait(false),
            [.. rows.OrderBy(t => t.TierLevel).Select(mapper.Map<InvoiceApprovalTierDto>)]);
    }

    private async Task<Guid?> CostCenterOfAsync(ApprovalMatrix matrix, CancellationToken cancellationToken) =>
        (await rules.ListAsync(r => r.ApprovalMatrixId == matrix.Id && r.CostCenterId != null, cancellationToken).ConfigureAwait(false)).Select(r => r.CostCenterId).FirstOrDefault();
"""),
    dict(name="NewApprovalMatrix", ns="Approvals", doc="The header of an approval matrix to create.",
         record="/// <param name=\"CodePrefix\">The prefix of the generated code.</param>\n/// <param name=\"Target\">The document type the matrix governs.</param>\n/// <param name=\"Name\">The name.</param>\n/// <param name=\"CostCenterId\">The cost center the matrix is limited to.</param>\n/// <param name=\"DefaultCurrency\">The currency of the tiers that carry none.</param>\npublic sealed record NewApprovalMatrix(string CodePrefix, string Target, string Name, Guid? CostCenterId, string DefaultCurrency);\n"),
    dict(name="SupplierInvoiceApprovalSnapshot", ns="Approvals", doc="The approval fields of a supplier invoice.",
         record="/// <param name=\"Id\">The invoice identifier.</param>\n/// <param name=\"ApprovalStatus\">The approval status.</param>\n/// <param name=\"TotalAmount\">The total amount.</param>\n/// <param name=\"CostCenterId\">The cost center.</param>\n/// <param name=\"WorkflowInstanceId\">The approval workflow instance.</param>\n/// <param name=\"DecidedAt\">When the approval was decided.</param>\n/// <param name=\"IsPaymentBlocked\">Whether the approval status blocks the payment.</param>\npublic sealed record SupplierInvoiceApprovalSnapshot(Guid Id, string ApprovalStatus, decimal TotalAmount, Guid? CostCenterId, Guid? WorkflowInstanceId, DateTime? DecidedAt, bool IsPaymentBlocked);\n"),
    dict(name="ISupplierInvoiceApprovals", ns="Approvals", doc="Reads and changes the approval fields of the supplier (passive) invoices of the purchases slice, whose entity keeps them read only.",
         record="""public interface ISupplierInvoiceApprovals
{
    /// <summary>
    /// Finds the approval fields of a supplier invoice.
    /// </summary>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The snapshot, or <see langword="null"/> when the invoice does not exist in the tenant.</returns>
    public Task<SupplierInvoiceApprovalSnapshot?> FindAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Stores the outcome of a submission for approval.
    /// </summary>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="status">The new approval status.</param>
    /// <param name="costCenterId">The cost center of the invoice.</param>
    /// <param name="submittedBy">Who submitted the invoice.</param>
    /// <param name="decidedAt">When the approval was decided, or <see langword="null"/> while it is open.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the invoice is saved.</returns>
    public Task ApplySubmissionAsync(Guid id, string status, Guid? costCenterId, Guid? submittedBy, DateTime? decidedAt, CancellationToken cancellationToken);
}
"""),
    dict(name="CreateProcurementApprovalMatrixCommand", ns="Approvals", doc="Creates a procurement approval matrix (\"POST /api/v1/procurement/approval-matrices\").",
         usings=["FatturaFacile.Application.Messaging"],
         record="""/// <param name="Target">The document type: purchase_order or purchase_requisition.</param>
/// <param name="Name">The name.</param>
/// <param name="CostCenterId">The cost center the matrix is limited to.</param>
/// <param name="Tiers">The tiers.</param>
public sealed record CreateProcurementApprovalMatrixCommand(Optional<string?> Target, Optional<string?> Name, Optional<Guid?> CostCenterId, Optional<IReadOnlyList<ApprovalTierInput>?> Tiers)
    : ICommand<ProcurementApprovalMatrixDto>, ITransactionalRequest;
"""),
    dict(name="CreateProcurementApprovalMatrixCommandValidator", ns="Approvals", base="AbstractValidator<CreateProcurementApprovalMatrixCommand>", doc="Validates <see cref=\"CreateProcurementApprovalMatrixCommand\"/> with the rules of the Laravel form request.",
         usings=["FatturaFacile.Application.Sales.BoundedContext", "FatturaFacile.Domain.Buying", "FluentValidation"],
         body="""
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateProcurementApprovalMatrixCommandValidator"/> class.
    /// </summary>
    public CreateProcurementApprovalMatrixCommandValidator()
    {
        this.RequiredChoice(c => c.Target.Value, "target", [.. ApprovalTargets.ProcurementKeys.Keys]);
        this.RequiredText(c => c.Name.Value, "name", 255);
        _ = RuleFor(c => c.Tiers.Value).NotNull().WithMessage(SbcRules.Required("tiers")).OverridePropertyName("tiers");
        _ = RuleFor(c => c.Tiers.Value).Must(tiers => tiers!.Count > 0).WithMessage("The tiers field must have at least 1 items.").When(c => c.Tiers.Value is not null).OverridePropertyName("tiers");
        _ = RuleFor(c => c.Tiers.Value).Custom((tiers, context) => ApprovalTierRules.Check(tiers, context, withCurrency: true));
    }
"""),
    dict(name="CreateInvoiceApprovalMatrixCommand", ns="Approvals", doc="Creates a supplier invoice approval matrix (\"POST /api/v1/invoice-approvals/matrices\").",
         usings=["FatturaFacile.Application.Messaging"],
         record="""/// <param name="Name">The name.</param>
/// <param name="CostCenterId">The cost center the matrix is limited to.</param>
/// <param name="Tiers">The tiers.</param>
public sealed record CreateInvoiceApprovalMatrixCommand(Optional<string?> Name, Optional<Guid?> CostCenterId, Optional<IReadOnlyList<ApprovalTierInput>?> Tiers)
    : ICommand<InvoiceApprovalMatrixDto>, ITransactionalRequest;
"""),
    dict(name="CreateInvoiceApprovalMatrixCommandValidator", ns="Approvals", base="AbstractValidator<CreateInvoiceApprovalMatrixCommand>", doc="Validates <see cref=\"CreateInvoiceApprovalMatrixCommand\"/> with the rules of the Laravel form request.",
         usings=["FatturaFacile.Application.Sales.BoundedContext", "FluentValidation"],
         body="""
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateInvoiceApprovalMatrixCommandValidator"/> class.
    /// </summary>
    public CreateInvoiceApprovalMatrixCommandValidator()
    {
        this.RequiredText(c => c.Name.Value, "name", 255);
        _ = RuleFor(c => c.Tiers.Value).NotNull().WithMessage(SbcRules.Required("tiers")).OverridePropertyName("tiers");
        _ = RuleFor(c => c.Tiers.Value).Must(tiers => tiers!.Count > 0).WithMessage("The tiers field must have at least 1 items.").When(c => c.Tiers.Value is not null).OverridePropertyName("tiers");
        _ = RuleFor(c => c.Tiers.Value).Custom((tiers, context) => ApprovalTierRules.Check(tiers, context, withCurrency: false));
    }
"""),
]

PROC_TARGETS = "ApprovalTargets.ProcurementKeys.Values.ToList()"

SPECS = [
    dict(name="ListProcurementApprovalMatrices", ns="Approvals", kind="query", result="IReadOnlyList<ProcurementApprovalMatrixDto>", doc="Lists the active procurement approval matrices (\"GET /api/v1/procurement/approval-matrices\").",
         usings=["FatturaFacile.Domain.Buying"], deps=[("ApprovalMatrixService", "service")],
         body="""
var rows = await service.ActiveAsync([.. ApprovalTargets.ProcurementKeys.Values], cancellationToken).ConfigureAwait(false);
var result = new List<ProcurementApprovalMatrixDto>();
foreach (var row in rows)
{
    result.Add(await service.PresentProcurementAsync(row, cancellationToken).ConfigureAwait(false));
}

return result;
"""),
    dict(name="CreateProcurementApprovalMatrix", ns="Approvals", kind="cmd-existing", result="ProcurementApprovalMatrixDto", hdoc="creates an active matrix with its tiers; a user approver must be a member of the tenant",
         usings=["FatturaFacile.Application.Sales.Receivables", "FatturaFacile.Domain.Buying"], deps=[("ApprovalMatrixService", "service"), ("ReceivablesSettings", "receivables")],
         body="""
var tiers = request.Tiers.Value!;
await service.EnsureApproversAsync(tiers, cancellationToken).ConfigureAwait(false);
var target = request.Target.Value!;
var currency = (await receivables.DefaultCurrencyAsync(cancellationToken).ConfigureAwait(false)).ToUpperInvariant();
var spec = new NewApprovalMatrix(target[..Math.Min(8, target.Length)].ToUpperInvariant(), ApprovalTargets.ProcurementKeys[target], request.Name.Value!, request.CostCenterId.Value, currency);
var matrix = await service.CreateAsync(spec, tiers, cancellationToken).ConfigureAwait(false);
return await service.PresentProcurementAsync(matrix, cancellationToken).ConfigureAwait(false);
"""),
    dict(name="DeleteProcurementApprovalMatrix", ns="Approvals", kind="command", result="Unit", doc="Deactivates and deletes a procurement approval matrix (\"DELETE /api/v1/procurement/approval-matrices/{id}\").", params=["Guid Id"], req_usings=["MediatR"],
         usings=["FatturaFacile.Domain.Buying"], deps=[("ApprovalMatrixService", "service")],
         body="""
var matrix = await service.FindAsync(request.Id, [.. ApprovalTargets.ProcurementKeys.Values], cancellationToken).ConfigureAwait(false);
await service.DeactivateAsync(matrix, remove: true, cancellationToken).ConfigureAwait(false);
return Unit.Value;
"""),
    dict(name="ListInvoiceApprovalMatrices", ns="Approvals", kind="query", result="IReadOnlyList<InvoiceApprovalMatrixDto>", doc="Lists the active supplier invoice approval matrices (\"GET /api/v1/invoice-approvals/matrices\").",
         usings=["FatturaFacile.Domain.Buying"], deps=[("ApprovalMatrixService", "service")],
         body="""
var rows = await service.ActiveAsync([ApprovalTargets.PassiveInvoice], cancellationToken).ConfigureAwait(false);
var result = new List<InvoiceApprovalMatrixDto>();
foreach (var row in rows)
{
    result.Add(await service.PresentInvoiceAsync(row, cancellationToken).ConfigureAwait(false));
}

return result;
"""),
    dict(name="CreateInvoiceApprovalMatrix", ns="Approvals", kind="cmd-existing", result="InvoiceApprovalMatrixDto", hdoc="creates an active matrix with its tiers; a user approver must be a member of the tenant",
         usings=["FatturaFacile.Application.Sales.Receivables", "FatturaFacile.Domain.Buying"], deps=[("ApprovalMatrixService", "service"), ("ReceivablesSettings", "receivables")],
         body="""
var tiers = request.Tiers.Value!;
await service.EnsureApproversAsync(tiers, cancellationToken).ConfigureAwait(false);
var currency = (await receivables.DefaultCurrencyAsync(cancellationToken).ConfigureAwait(false)).ToUpperInvariant();
var spec = new NewApprovalMatrix("PI", ApprovalTargets.PassiveInvoice, request.Name.Value!, request.CostCenterId.Value, currency);
var matrix = await service.CreateAsync(spec, tiers, cancellationToken).ConfigureAwait(false);
return await service.PresentInvoiceAsync(matrix, cancellationToken).ConfigureAwait(false);
"""),
    dict(name="DeactivateInvoiceApprovalMatrix", ns="Approvals", kind="command", result="Unit", doc="Deactivates a supplier invoice approval matrix (\"DELETE /api/v1/invoice-approvals/matrices/{id}\").", params=["Guid Id"], req_usings=["MediatR"],
         usings=["FatturaFacile.Domain.Buying"], deps=[("ApprovalMatrixService", "service")],
         body="""
var matrix = await service.FindAsync(request.Id, [ApprovalTargets.PassiveInvoice], cancellationToken).ConfigureAwait(false);
await service.DeactivateAsync(matrix, remove: false, cancellationToken).ConfigureAwait(false);
return Unit.Value;
"""),
    dict(name="GetSupplierInvoiceApproval", ns="Approvals", kind="query", result="SupplierInvoiceApprovalDto", doc="Shows the approval state of a supplier invoice (\"GET /api/v1/procurement/supplier-invoices/{id}/approval\").", params=["Guid Id"],
         usings=["FatturaFacile.Domain.Exceptions"], deps=[("ISupplierInvoiceApprovals", "invoices")],
         body="""
var invoice = await invoices.FindAsync(request.Id, cancellationToken).ConfigureAwait(false)
    ?? throw EntityNotFoundException.For("PassiveInvoice", request.Id);
return new SupplierInvoiceApprovalDto(invoice.Id, invoice.ApprovalStatus, invoice.IsPaymentBlocked, invoice.CostCenterId, invoice.WorkflowInstanceId, invoice.DecidedAt, []);
"""),
    dict(name="SubmitSupplierInvoiceApproval", ns="Approvals", kind="cmd-existing", result="SupplierInvoiceApprovalDto", hdoc="submits an invoice that waits for, was refused or is in approval: it is approved at once when no matrix tier applies, otherwise it enters the approval",
         usings=["FatturaFacile.Application.Abstractions", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Purchases"],
         deps=[("ISupplierInvoiceApprovals", "invoices"), ("ApprovalMatrixService", "matrices"), ("ICurrentUserService", "currentUser"), ("IDateTimeProvider", "clock")],
         fields=["    private static readonly string[] SubmittableStatuses = [PassiveInvoiceStatuses.ApprovalPending, PassiveInvoiceStatuses.ApprovalRejected, PassiveInvoiceStatuses.ApprovalInApproval];"],
         body="""
var invoice = await invoices.FindAsync(request.Id, cancellationToken).ConfigureAwait(false)
    ?? throw EntityNotFoundException.For("PassiveInvoice", request.Id);
if (!SubmittableStatuses.Contains(invoice.ApprovalStatus, StringComparer.Ordinal))
{
    throw new ConflictException("invoice_approval_nothing_to_submit", $"This invoice is {invoice.ApprovalStatus}: nothing to submit.");
}

var costCenter = request.CostCenterId.Value ?? invoice.CostCenterId;
var tiers = await matrices.InvoiceTiersForAsync(invoice.TotalAmount, costCenter, cancellationToken).ConfigureAwait(false);
var open = tiers.Count > 0;
var decidedAt = open ? (DateTime?)null : clock.UtcNow;
var status = open ? PassiveInvoiceStatuses.ApprovalInApproval : PassiveInvoiceStatuses.ApprovalNotRequired;
await invoices.ApplySubmissionAsync(invoice.Id, status, costCenter, currentUser.UserId, decidedAt, cancellationToken).ConfigureAwait(false);
return new SupplierInvoiceApprovalDto(invoice.Id, status, PassiveInvoiceStatuses.PaymentBlocking.Contains(status, StringComparer.Ordinal), costCenter, WorkflowInstanceId: null, decidedAt, []);
"""),
]
