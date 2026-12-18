// <copyright file="DraftTimeAndMaterialsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>
/// Handles <see cref="DraftTimeAndMaterialsCommand"/>: invoices the lines of the plan, marks the hours and costs they bill as
/// invoiced and records the billing event. The contract must be active and its model must bill hours and costs. Nothing is
/// invoiced when there is nothing to bill, or when the cap of the contract is already reached.
/// </summary>
/// <param name="projects">The projects.</param>
/// <param name="access">The management rights.</param>
/// <param name="book">The billing contracts.</param>
/// <param name="planner">The planner of the draft.</param>
/// <param name="invoicer">The invoice engine.</param>
/// <param name="wording">The wording of the invoices.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="entries">The time entries.</param>
/// <param name="costs">The cost entries.</param>
/// <param name="events">The billing events.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class DraftTimeAndMaterialsCommandHandler(
    ProjectBook projects,
    PrjAccess access,
    BillingBook book,
    TimeAndMaterialsPlanner planner,
    BillingInvoicer invoicer,
    BillingWording wording,
    ITenantCalendar calendar,
    IRepository<PrjTimeEntry> entries,
    IRepository<PrjCostEntry> costs,
    IRepository<PrjBillingEvent> events,
    PrjJournal journal,
    IUnitOfWork unitOfWork) : IRequestHandler<DraftTimeAndMaterialsCommand, InvoiceDraftDto>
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
        var plan = await planner.PlanAsync(project, contract, upTo, cancellationToken).ConfigureAwait(false);
        var billed = plan.Lines.Where(l => l.Line.Amount > 0m).ToList();
        if (billed.Count == 0)
        {
            throw plan.CappedOut != 0m ? BillingErrors.CapReached() : BillingErrors.NothingToBill();
        }

        var taxRate = request.TaxRate.Value!.Value;
        IReadOnlyList<InvoiceLineDraft> drafts = [.. billed.Select(l => new InvoiceLineDraft(l.Line.Description, l.Line.Quantity, l.Line.UnitPrice, taxRate) { Uom = l.Line.Uom })];
        var notes = await wording.TimeAndMaterialsNotesAsync(contract, project.ProjectNumber, upTo, cancellationToken).ConfigureAwait(false);
        var invoice = await invoicer.IssueAsync(project, contract.CurrencyCode, notes, drafts, milestoneId: null, contract, cancellationToken).ConfigureAwait(false);
        var timeIds = billed.SelectMany(l => l.TimeEntries).ToHashSet();
        var costIds = billed.SelectMany(l => l.CostEntries).ToHashSet();
        foreach (var entry in await entries.ListAsync(e => timeIds.Contains(e.Id), cancellationToken).ConfigureAwait(false))
        {
            entry.InvoiceId = invoice.Id;
            entry.BillingStatus = PrjTimesheetVocabulary.Billed;
            entries.Update(entry);
        }

        foreach (var cost in await costs.ListAsync(c => costIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
        {
            cost.InvoiceId = invoice.Id;
            costs.Update(cost);
        }

        var total = billed.Sum(l => l.Line.Amount);
        var billing = new PrjBillingEvent
        {
            ProjectId = project.Id,
            EventType = PrjBillingVocabulary.EventTimeAndMaterials,
            SourceReferenceId = contract.Id,
            BillingAmount = total,
            Status = PrjBillingVocabulary.EventInvoiced,
            InvoiceId = invoice.Id,
        };
        billing.AssignCompany(project.CompanyId);
        await events.AddAsync(billing, cancellationToken).ConfigureAwait(false);
        await journal.RecordAsync(
            project,
            "billing_drafted",
            string.Create(CultureInfo.InvariantCulture, $"Draft T&M invoice of {total:0.00} up to {upTo:yyyy-MM-dd}"),
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["invoice_id"] = invoice.Id, ["capped_out"] = plan.CappedOut },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await invoicer.RefreshRevenueAsync(project, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return InvoiceDraftDto.From(invoice, project.Id);
    }
}
