// <copyright file="GetUnbilledSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>
/// Handles <see cref="GetUnbilledSummaryQuery"/>: the net amount of the issued invoices of the project less its credit notes, the
/// invoices not issued, the hours and costs in the billing queue, the completed milestones not billed, the open SAL certificates,
/// the guarantee retention and the latest valuation run of the work in progress.
/// </summary>
/// <param name="projects">The projects.</param>
/// <param name="book">The billing contracts.</param>
/// <param name="invoices">The invoices of the project.</param>
/// <param name="queue">The billing queue.</param>
/// <param name="certificates">The SAL certificates.</param>
/// <param name="runs">The work in progress valuation runs.</param>
public sealed class GetUnbilledSummaryQueryHandler(
    ProjectBook projects,
    BillingBook book,
    ProjectInvoiceReader invoices,
    BillingQueueReader queue,
    IRepository<PrjSalCertificate> certificates,
    IRepository<PrjWipValuationRun> runs) : IRequestHandler<GetUnbilledSummaryQuery, UnbilledSummaryDto>
{
    /// <inheritdoc/>
    public Task<UnbilledSummaryDto> Handle(GetUnbilledSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static LatestWipDto Describe(PrjWipValuationRun run) => new()
    {
        PeriodEndDate = run.PeriodEndDate,
        RecognizedRevenueToDate = CostFigures.Amount(run.RecognizedRevenueToDate),
        BilledToDate = CostFigures.Amount(run.BilledToDate),
        WipAssetOrDeferredRevenueDiff = CostFigures.Amount(run.WipAssetOrDeferredRevenueDiff),
        Nature = run.WipAssetOrDeferredRevenueDiff < 0m ? "contract_liability" : "contract_asset",
    };

    private async Task<UnbilledSummaryDto> HandleCoreAsync(GetUnbilledSummaryQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var contract = await book.FindAsync(project.Id, cancellationToken).ConfigureAwait(false);
        string[] openStatuses = [.. PrjBillingVocabulary.OpenSalStatuses];
        var open = await certificates
            .ListAsync(s => s.ProjectId == project.Id && openStatuses.Contains(s.Status), cancellationToken)
            .ConfigureAwait(false);
        var latest = (await runs.ListAsync(v => v.ProjectId == project.Id, cancellationToken).ConfigureAwait(false)).OrderByDescending(v => v.PeriodEndDate).FirstOrDefault();
        return new UnbilledSummaryDto
        {
            ProjectId = project.Id,
            Currency = contract?.CurrencyCode ?? project.Currency,
            BillingModel = contract?.BillingModel,
            ContractValue = contract?.ContractTotalValue ?? project.ContractValue,
            BilledToDate = await invoices.BilledRevenueAsync(project.Id, cancellationToken).ConfigureAwait(false),
            DraftBilling = await invoices.DraftBillingAsync(project.Id, cancellationToken).ConfigureAwait(false),
            UnbilledTimeAndMaterials = await queue.UnbilledValueAsync(project.Id, contract, cancellationToken).ConfigureAwait(false),
            UnbilledMilestones = await queue.UnbilledMilestonesAsync(project.Id, cancellationToken).ConfigureAwait(false),
            OpenSalCertificates = open.Count,
            OpenSalInvoiceAmount = CostFigures.Amount(open.Sum(s => s.InvoiceAmount)),
            Retention = contract is null ? null : await book.BalanceAsync(contract, cancellationToken).ConfigureAwait(false),
            LatestWipRun = latest is null ? null : Describe(latest),
        };
    }
}
