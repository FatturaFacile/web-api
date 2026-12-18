// <copyright file="BillProjectTimeAndMaterialsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>
/// Handles <see cref="BillProjectTimeAndMaterialsCommand"/>: the billing of a project without billing contract. Hours are billed at the
/// charge rate they carry and costs at cost, in the currency of the project; no cap, markup or retention applies. A project that has a
/// billing contract is billed through it.
/// </summary>
/// <param name="projects">The projects.</param>
/// <param name="access">The management rights.</param>
/// <param name="book">The billing contracts.</param>
/// <param name="planner">The planner of the draft.</param>
/// <param name="biller">The biller.</param>
/// <param name="wording">The wording of the invoices.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class BillProjectTimeAndMaterialsCommandHandler(
    ProjectBook projects,
    PrjAccess access,
    BillingBook book,
    TimeAndMaterialsPlanner planner,
    TimeAndMaterialsBiller biller,
    BillingWording wording,
    ITenantCalendar calendar) : IRequestHandler<BillProjectTimeAndMaterialsCommand, InvoiceDraftDto>
{
    /// <inheritdoc/>
    public Task<InvoiceDraftDto> Handle(BillProjectTimeAndMaterialsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InvoiceDraftDto> HandleCoreAsync(BillProjectTimeAndMaterialsCommand request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        BillingBook.EnsureOpen(project);
        if (await book.FindAsync(project.Id, cancellationToken).ConfigureAwait(false) is not null)
        {
            throw BillingErrors.ContractExists();
        }

        var upTo = request.UpToDate.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var currency = string.IsNullOrEmpty(project.Currency) ? "EUR" : project.Currency;
        var plan = await planner.PlanProjectAsync(project, upTo, cancellationToken).ConfigureAwait(false);
        var notes = await wording.TimeAndMaterialsNotesAsync(currency, project.ProjectNumber, upTo, cancellationToken).ConfigureAwait(false);
        return await biller.BillAsync(project, contract: null, currency, plan, upTo, request.TaxRate.Value!.Value, notes, cancellationToken).ConfigureAwait(false);
    }
}
