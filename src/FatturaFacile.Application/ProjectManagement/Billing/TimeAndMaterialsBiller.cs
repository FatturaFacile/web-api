// <copyright file="TimeAndMaterialsBiller.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>
/// Invoices the lines of a time and materials plan, marks the hours and costs they bill as invoiced and records the billing event (Mod 081).
/// The plan of a contract and the plan of a project without contract are billed the same way. Nothing is invoiced when there is nothing to
/// bill, or when the cap of the contract is already reached. The caller owns the transaction.
/// </summary>
/// <param name="invoicer">The invoice engine.</param>
/// <param name="entries">The time entries.</param>
/// <param name="costs">The cost entries.</param>
/// <param name="events">The billing events.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TimeAndMaterialsBiller(
    BillingInvoicer invoicer,
    IRepository<PrjTimeEntry> entries,
    IRepository<PrjCostEntry> costs,
    IRepository<PrjBillingEvent> events,
    PrjJournal journal,
    IUnitOfWork unitOfWork)
{
    /// <summary>Bills a plan.</summary>
    /// <param name="project">The project.</param>
    /// <param name="contract">The contract, or <see langword="null"/> for a project without one.</param>
    /// <param name="currency">The currency of the invoice.</param>
    /// <param name="plan">The plan.</param>
    /// <param name="upTo">The last day billed.</param>
    /// <param name="taxRate">The VAT rate of the lines.</param>
    /// <param name="notes">The notes of the invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoice.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">There is nothing to bill.</exception>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The inputs of one billing.")]
    public Task<InvoiceDraftDto> BillAsync(PrjProject project, PrjBillingContract? contract, string currency, TimeAndMaterialsPlan plan, DateOnly upTo, decimal taxRate, string notes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(plan);
        return BillCoreAsync(project, contract, currency, plan, upTo, taxRate, notes, cancellationToken);
    }

    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The inputs of one billing.")]
    private async Task<InvoiceDraftDto> BillCoreAsync(PrjProject project, PrjBillingContract? contract, string currency, TimeAndMaterialsPlan plan, DateOnly upTo, decimal taxRate, string notes, CancellationToken cancellationToken)
    {
        var billed = plan.Lines.Where(l => l.Line.Amount > 0m).ToList();
        if (billed.Count == 0)
        {
            throw plan.CappedOut != 0m ? BillingErrors.CapReached() : BillingErrors.NothingToBill();
        }

        IReadOnlyList<InvoiceLineDraft> drafts = [.. billed.Select(l => new InvoiceLineDraft(l.Line.Description, l.Line.Quantity, l.Line.UnitPrice, taxRate) { Uom = l.Line.Uom })];
        var invoice = await invoicer.IssueAsync(project, currency, notes, drafts, milestoneId: null, contract, cancellationToken).ConfigureAwait(false);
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
            SourceReferenceId = contract?.Id,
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
