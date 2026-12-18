// <copyright file="DraftTimeAndMaterialsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.ProjectManagement.Retainer;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ProjectManagement;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>
/// Handles <see cref="DraftTimeAndMaterialsCommand"/>: a contract that draws on a prepaid retainer first burns the hours the bank covers,
/// then invoices the lines of the plan. The contract must be active and its model must bill hours and costs. Nothing is invoiced when
/// there is nothing to bill, or when the cap of the contract is already reached.
/// </summary>
/// <param name="projects">The projects.</param>
/// <param name="access">The management rights.</param>
/// <param name="book">The billing contracts.</param>
/// <param name="planner">The planner of the draft.</param>
/// <param name="retainer">The retainer.</param>
/// <param name="biller">The biller.</param>
/// <param name="wording">The wording of the invoices.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class DraftTimeAndMaterialsCommandHandler(
    ProjectBook projects,
    PrjAccess access,
    BillingBook book,
    TimeAndMaterialsPlanner planner,
    RetainerBook retainer,
    TimeAndMaterialsBiller biller,
    BillingWording wording,
    ITenantCalendar calendar) : IRequestHandler<DraftTimeAndMaterialsCommand, InvoiceDraftDto>
{
    /// <inheritdoc/>
    public Task<InvoiceDraftDto> Handle(DraftTimeAndMaterialsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InvoiceDraftDto> HandleCoreAsync(DraftTimeAndMaterialsCommand request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        var contract = await book.RequireAsync(project.Id, cancellationToken).ConfigureAwait(false);
        BillingBook.EnsureBillable(project, contract, PrjBillingVocabulary.BillsTimeAndMaterials);
        var upTo = request.UpToDate.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        if (PrjBillingVocabulary.UsesRetainer(contract.BillingModel))
        {
            _ = await retainer.ConsumeAsync(project, contract, upTo, cancellationToken).ConfigureAwait(false);
        }

        var plan = await planner.PlanAsync(project, contract, upTo, cancellationToken).ConfigureAwait(false);
        var notes = await wording.TimeAndMaterialsNotesAsync(contract, project.ProjectNumber, upTo, cancellationToken).ConfigureAwait(false);
        return await biller.BillAsync(project, contract, contract.CurrencyCode, plan, upTo, request.TaxRate.Value!.Value, notes, cancellationToken).ConfigureAwait(false);
    }
}
