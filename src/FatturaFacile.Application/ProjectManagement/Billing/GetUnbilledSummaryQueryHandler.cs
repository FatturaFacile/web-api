// <copyright file="GetUnbilledSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>
/// Handles <see cref="GetUnbilledSummaryQuery"/>: the net amount of the issued invoices of the project less its credit notes, the
/// invoices not issued, the hours and costs in the billing queue, the completed milestones not billed, the open SAL certificates,
/// the guarantee retention and the latest valuation of the work in progress.
/// </summary>
/// <param name="projects">The projects.</param>
/// <param name="book">The billing contracts.</param>
/// <param name="invoices">The sales invoices.</param>
/// <param name="entries">The time entries.</param>
/// <param name="costs">The cost entries.</param>
/// <param name="milestones">The milestones.</param>
/// <param name="certificates">The SAL certificates.</param>
/// <param name="valuations">The work in progress valuations.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one read model, injected.")]
[SuppressMessage("Major Code Smell", "S1067:Expressions should not be too complex", Justification = "Query predicates translated to SQL.")]
public sealed class GetUnbilledSummaryQueryHandler(
    ProjectBook projects,
    BillingBook book,
    IRepository<Invoice> invoices,
    IRepository<PrjTimeEntry> entries,
    IRepository<PrjCostEntry> costs,
    IRepository<PrjMilestone> milestones,
    IRepository<PrjSalCertificate> certificates,
    IRepository<PrjWipValuation> valuations) : IRequestHandler<GetUnbilledSummaryQuery, UnbilledSummaryDto>
{
    /// <inheritdoc/>
    public Task<UnbilledSummaryDto> Handle(GetUnbilledSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static LatestWipDto Describe(PrjWipValuation run) => new()
    {
        AsOfDate = run.AsOfDate,
        PocPct = run.PocPct,
        AccruedWipAssetAmount = run.AccruedWipAssetAmount,
        DeferredRevenueLiabilityAmount = run.DeferredRevenueLiabilityAmount,
        StandardApplied = run.StandardApplied,
        Nature = run.DeferredRevenueLiabilityAmount > 0m ? "contract_liability" : "contract_asset",
    };

    private async Task<UnbilledSummaryDto> HandleCoreAsync(GetUnbilledSummaryQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var contract = await book.FindAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var found = await invoices.ListAsync(i => i.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        var billed = found.Where(i => string.Equals(i.Status, InvoiceStatuses.Posted, StringComparison.Ordinal)).Sum(i => i.IsCreditNote ? -i.TotalNet : i.TotalNet);
        var draft = found.Where(i => string.Equals(i.Status, InvoiceStatuses.Draft, StringComparison.Ordinal) && !i.IsCreditNote).Sum(i => i.TotalNet);
        var hours = (await entries
            .ListAsync(e => e.ProjectId == project.Id && e.BillingStatus == PrjTimesheetVocabulary.ReadyToBill && e.IsBillable && e.InvoiceId == null, cancellationToken)
            .ConfigureAwait(false)).Sum(e => e.TotalCharge);
        var recharges = (await costs
            .ListAsync(
                c => c.ProjectId == project.Id && c.ApprovalStatus == PrjCostVocabulary.Approved && c.IsBillable && c.CostSourceType != PrjCostVocabulary.TimesheetSource && c.InvoiceId == null,
                cancellationToken).ConfigureAwait(false)).Sum(c => c.TotalCost);
        var unbilledMilestones = await milestones
            .CountAsync(m => m.ProjectId == project.Id && m.IsCompleted && !m.IsBilled && (m.BillingAmount > 0m || m.BillingPercentage > 0m), cancellationToken)
            .ConfigureAwait(false);
        string[] openStatuses = [.. PrjBillingVocabulary.OpenSalStatuses];
        var open = await certificates
            .ListAsync(s => s.ProjectId == project.Id && openStatuses.Contains(s.Status), cancellationToken)
            .ConfigureAwait(false);
        var latest = (await valuations.ListAsync(v => v.ProjectId == project.Id, cancellationToken).ConfigureAwait(false)).OrderByDescending(v => v.AsOfDate).ThenByDescending(v => v.CreatedAt).FirstOrDefault();
        return new UnbilledSummaryDto
        {
            ProjectId = project.Id,
            Currency = contract?.CurrencyCode ?? project.Currency,
            BillingModel = contract?.BillingModel,
            ContractValue = contract?.ContractTotalValue ?? project.ContractValue,
            BilledToDate = CostFigures.Amount(billed),
            DraftBilling = CostFigures.Amount(draft),
            UnbilledTimeAndMaterials = CostFigures.Amount(hours + recharges),
            UnbilledMilestones = unbilledMilestones,
            OpenSalCertificates = open.Count,
            OpenSalInvoiceAmount = CostFigures.Amount(open.Sum(s => s.InvoiceAmount)),
            Retention = contract is null ? null : await book.BalanceAsync(contract, cancellationToken).ConfigureAwait(false),
            LatestWipRun = latest is null ? null : Describe(latest),
        };
    }
}
