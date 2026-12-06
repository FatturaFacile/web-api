base = r"C:\Users\david\source\repos\FatturaFacile.Api.w5\FatturaFacile.Application\Buying\Requisitions" + "\\"


def edit(path, pairs):
    p = base + path
    s = open(p, encoding="utf-8").read()
    for a, b in pairs:
        if a not in s:
            print("MISSING", path, a[:70])
        s = s.replace(a, b)
    open(p, "w", encoding="utf-8").write(s)


edit("RequisitionApprovalChain.cs", [
    ("""        if (memberRole is null)
        {
            return false;
        }

        if (string.Equals(memberRole, tier.ApproverValue, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return tier.ApproverValue switch
        {
            "cfo" => memberRole is "ceo" or TenantRoles.Owner,
            "division_director" => memberRole is TenantRoles.Owner or TenantRoles.Admin,
            "department_manager" => memberRole is TenantRoles.Owner or TenantRoles.Admin or "purchasing" or "procurement_manager",
            _ => memberRole == TenantRoles.Owner,
        };""",
     """        var equal = string.Equals(memberRole, tier.ApproverValue, StringComparison.OrdinalIgnoreCase);
        var escalated = tier.ApproverValue switch
        {
            "cfo" => StatusMatch.In(memberRole, "ceo", TenantRoles.Owner),
            "division_director" => StatusMatch.In(memberRole, TenantRoles.Owner, TenantRoles.Admin),
            "department_manager" => StatusMatch.In(memberRole, TenantRoles.Owner, TenantRoles.Admin, "purchasing", "procurement_manager"),
            _ => StatusMatch.Is(memberRole, TenantRoles.Owner),
        };
        return equal || escalated;"""),
    ("using FatturaFacile.Domain.Platform;", "using FatturaFacile.Domain.Buying;\nusing FatturaFacile.Domain.Platform;"),
])

edit("RequisitionAssembler.cs", [
    ("""    public async Task<RequisitionDto> AssembleAsync(PurchaseRequisition requisition, bool withSteps, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requisition);
        var rows""", """    public Task<RequisitionDto> AssembleAsync(PurchaseRequisition requisition, bool withSteps, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requisition);
        return AssembleCoreAsync(requisition, withSteps, cancellationToken);
    }

    private static List<RequisitionApprovalStepDto> Steps(PurchaseRequisition requisition, IReadOnlyList<RequisitionApprovalLog> history)
    {
        var steps = new List<RequisitionApprovalStepDto>();
        foreach (var tier in RequisitionApprovalChain.Read(requisition.ApprovalChain))
        {
            var decision = history.LastOrDefault(l => l.ApprovalStepLevel == tier.Level && StatusMatch.In(l.Action, RequisitionApprovalLog.Approved, RequisitionApprovalLog.Rejected));
            var waiting = StatusMatch.Is(requisition.Status, RequisitionStatuses.PendingApproval) && requisition.CurrentApprovalLevel == tier.Level;
            var status = decision?.Action ?? (waiting ? "pending" : "upcoming");
            steps.Add(new RequisitionApprovalStepDto(tier.Level, tier.Label, tier.ApproverType, tier.ApproverValue, status, decision?.ApproverUserId, decision?.ActedAt, decision?.Comment));
        }

        return steps;
    }

    private async Task<RequisitionDto> AssembleCoreAsync(PurchaseRequisition requisition, bool withSteps, CancellationToken cancellationToken)
    {
        var rows"""),
    ("        var history = [.. (await logs", "        IReadOnlyList<RequisitionApprovalLog> history = [.. (await logs"),
    ("        var documents = [.. (await links", "        IReadOnlyList<RequisitionDocumentLink> documents = [.. (await links"),
    ("using FatturaFacile.Domain.Buying.Requisitions;", "using FatturaFacile.Domain.Buying;\nusing FatturaFacile.Domain.Buying.Requisitions;"),
])
# remove the old Steps method (second copy at the end of the file)
p = base + "RequisitionAssembler.cs"
s = open(p, encoding="utf-8").read()
first = s.index("    private static List<RequisitionApprovalStepDto> Steps(")
second = s.index("    private static List<RequisitionApprovalStepDto> Steps(", first + 10)
end = s.index("\n}\n", second)
s = s[:second].rstrip() + "\n}\n"
open(p, "w", encoding="utf-8").write(s)

edit("RequisitionBudgetCheck.cs", [
    ("IsOverBudget && EnforcementPolicy == HardBlock;", "IsOverBudget && string.Equals(EnforcementPolicy, HardBlock, StringComparison.Ordinal);"),
])

edit("RequisitionLineWriter.cs", [
    ("""    public async Task<decimal> ReplaceAsync(PurchaseRequisition requisition, IReadOnlyList<RequisitionLineInput> inputs, bool legacy, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requisition);
        ArgumentNullException.ThrowIfNull(inputs);
        foreach""", """    /// <exception cref="ValidationException">A catalog item is unknown or a description is missing.</exception>
    public Task<decimal> ReplaceAsync(PurchaseRequisition requisition, IReadOnlyList<RequisitionLineInput> inputs, bool legacy, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requisition);
        ArgumentNullException.ThrowIfNull(inputs);
        return ReplaceCoreAsync(requisition, inputs, legacy, cancellationToken);
    }

    private static ValidationException Failure(int index, string field, string message) =>
        new([new ValidationFailure("lines." + index.ToString(System.Globalization.CultureInfo.InvariantCulture) + "." + field, message)]);

    private async Task<decimal> ReplaceCoreAsync(PurchaseRequisition requisition, IReadOnlyList<RequisitionLineInput> inputs, bool legacy, CancellationToken cancellationToken)
    {
        foreach"""),
    ("""
    private static ValidationException Failure(int index, string field, string message) =>
        new([new ValidationFailure($"lines.{index}.{field}", message)]);
}""", "}"),
])

edit("SaveRequisitionCommandValidator.cs", [
    ("line.ItemType == RequisitionLineStatuses.CatalogItem && line.CatalogItemId is null", "StatusMatch.Is(line.ItemType, RequisitionLineStatuses.CatalogItem) && line.CatalogItemId is null"),
    ("using FatturaFacile.Domain.Buying.Requisitions;", "using FatturaFacile.Domain.Buying;\nusing FatturaFacile.Domain.Buying.Requisitions;"),
])

edit("SubmitRequisitionCommandValidator.cs", [
    ("""    public SubmitRequisitionCommandValidator() =>
        _ = RuleFor(c => c.Channel)
            .Must(channel => channel is "web" or "mobile")
            .WithMessage("The channel must be web or mobile.")
            .When(c => c.Channel is not null)
            .OverridePropertyName("channel");""", """    public SubmitRequisitionCommandValidator()
    {
        _ = RuleFor(c => c.Channel)
            .Must(channel => StatusMatch.In(channel, "web", "mobile"))
            .WithMessage("The channel must be web or mobile.")
            .When(c => c.Channel is not null)
            .OverridePropertyName("channel");
    }"""),
    ("using FluentValidation;", "using FatturaFacile.Domain.Buying;\nusing FluentValidation;"),
])
edit("DecideRequisitionCommandValidator.cs", [
    ("channel is \"web\" or \"mobile\"", "StatusMatch.In(channel, \"web\", \"mobile\")"),
    ("using FluentValidation;", "using FatturaFacile.Domain.Buying;\nusing FluentValidation;"),
])
edit("BudgetPreviewQueryValidator.cs", [
    ("currency is \"CHF\" or \"EUR\"", "StatusMatch.In(currency, \"CHF\", \"EUR\")"),
    ("using FluentValidation;", "using FatturaFacile.Domain.Buying;\nusing FluentValidation;"),
])
edit("ProductCatalogItemResolver.cs", [
    ("new ResolvedCatalogItem(null, null, null, \"PCS\", 0m)", "new ResolvedCatalogItem(SupplierCatalogId: null, SuggestedSupplierId: null, Description: null, UnitOfMeasure: \"PCS\", EstimatedUnitPrice: 0m)"),
])

edit("SubmitRequisitionCommandHandler.cs", [
    ("var actor = access.UserId;", "var actor = access.RequireUserId();"),
    ("""        await logs.AppendAsync(requisition, 0, actor, RequisitionApprovalLog.BudgetChecked, channel, check.IsOverBudget ? "Budget exceeded." : null, command.IpAddress, command.UserAgent, check.ToSnapshot(), cancellationToken).ConfigureAwait(false);""",
     """        await logs.AppendAsync(requisition, new RequisitionLogEntry(0, actor, RequisitionApprovalLog.BudgetChecked, channel, check.IsOverBudget ? "Budget exceeded." : null, command.IpAddress, command.UserAgent, check.ToSnapshot()), cancellationToken).ConfigureAwait(false);"""),
    ("""        await logs.AppendAsync(requisition, 0, actor, RequisitionApprovalLog.Submitted, channel, null, command.IpAddress, command.UserAgent, null, cancellationToken).ConfigureAwait(false);""",
     """        await logs.AppendAsync(requisition, new RequisitionLogEntry(0, actor, RequisitionApprovalLog.Submitted, channel, IpAddress: command.IpAddress, UserAgent: command.UserAgent), cancellationToken).ConfigureAwait(false);"""),
    ("""            await logs.AppendAsync(requisition, 0, actor, RequisitionApprovalLog.Approved, channel, "Auto-approved (no matching workflow tier required).", command.IpAddress, command.UserAgent, null, cancellationToken).ConfigureAwait(false);""",
     """            await logs.AppendAsync(requisition, new RequisitionLogEntry(0, actor, RequisitionApprovalLog.Approved, channel, "Auto-approved (no matching workflow tier required).", command.IpAddress, command.UserAgent), cancellationToken).ConfigureAwait(false);"""),
    ("using FatturaFacile.Domain.Buying.Requisitions;", "using FatturaFacile.Domain.Buying;\nusing FatturaFacile.Domain.Buying.Requisitions;"),
])
edit("DecideRequisitionCommandHandler.cs", [
    ("var actor = access.UserId;", "var actor = access.RequireUserId();"),
    ("""        await logs.AppendAsync(requisition, tier.Level, actor, action, channel, command.Comment, command.IpAddress, command.UserAgent, null, cancellationToken).ConfigureAwait(false);""",
     """        await logs.AppendAsync(requisition, new RequisitionLogEntry(tier.Level, actor, action, channel, command.Comment, command.IpAddress, command.UserAgent), cancellationToken).ConfigureAwait(false);"""),
])
edit("SaveRequisitionCommandHandler.cs", [
    ("new PurchaseRequisition(number.Number, access.UserId)", "new PurchaseRequisition(number.Number, access.RequireUserId())"),
])

edit("ListRequisitionsQueryHandler.cs", [
    ("""            var term = search.Trim().ToLowerInvariant();
            var viaLines = lines.Query().Where(l => l.Description.ToLower().Contains(term)).Select(l => l.PurchaseRequisitionId);
            query = query.Where(r => r.RequisitionNumber.ToLower().Contains(term) || r.Title.ToLower().Contains(term) || (r.EconomicJustification != null && r.EconomicJustification.ToLower().Contains(term)) || viaLines.Contains(r.Id));""",
     """            var term = search.Trim().ToLowerInvariant();
            var viaLines = lines.Query().Where(l => l.Description.ToLowerInvariant().Contains(term, StringComparison.Ordinal)).Select(l => l.PurchaseRequisitionId);
            var viaHeader = query.Where(r => r.RequisitionNumber.ToLowerInvariant().Contains(term, StringComparison.Ordinal) || r.Title.ToLowerInvariant().Contains(term, StringComparison.Ordinal));
            var viaJustification = query.Where(r => r.EconomicJustification != null && r.EconomicJustification.ToLowerInvariant().Contains(term, StringComparison.Ordinal));
            var matching = viaHeader.Select(r => r.Id).Union(viaJustification.Select(r => r.Id)).Union(viaLines);
            query = query.Where(r => matching.Contains(r.Id));"""),
    ("var actor = access.UserId;", "var actor = access.RequireUserId();"),
    ("""                .Where(r => !access.IsOwnerOf(r) && !approved.Contains(r.Id))
                .Where(r => RequisitionApprovalChain.Read(r.ApprovalChain).FirstOrDefault(t => t.Level == r.CurrentApprovalLevel) is { } tier && RequisitionApprovalChain.Allows(role, tier))""",
     """                .Where(r => !access.IsOwnerOf(r) && !approved.Contains(r.Id) && RequisitionApprovalChain.Read(r.ApprovalChain).FirstOrDefault(t => t.Level == r.CurrentApprovalLevel) is { } tier && RequisitionApprovalChain.Allows(role, tier))"""),
])
