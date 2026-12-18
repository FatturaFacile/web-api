// <copyright file="BillMilestoneCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>
/// Handles <see cref="BillMilestoneCommand"/>: the milestone must be completed and not billed yet and the contract must be active
/// and bill milestones. The amount is the billing amount of the milestone, else its percentage of the value of the project. The
/// retention of the contract is withheld on the net amount of the invoice.
/// </summary>
/// <param name="projects">The projects.</param>
/// <param name="access">The management rights.</param>
/// <param name="book">The billing contracts.</param>
/// <param name="milestones">The milestones.</param>
/// <param name="invoicer">The invoice engine.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="events">The billing events.</param>
/// <param name="retention">The retention ledger.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class BillMilestoneCommandHandler(
    ProjectBook projects,
    PrjAccess access,
    BillingBook book,
    IRepository<PrjMilestone> milestones,
    BillingInvoicer invoicer,
    ITenantCalendar calendar,
    IRepository<PrjBillingEvent> events,
    IRepository<PrjRetentionLedgerEntry> retention,
    PrjJournal journal,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IRequestHandler<BillMilestoneCommand, InvoiceDraftDto>
{
    /// <inheritdoc/>
    public Task<InvoiceDraftDto> Handle(BillMilestoneCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InvoiceDraftDto> HandleCoreAsync(BillMilestoneCommand request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        var contract = await book.RequireAsync(project.Id, cancellationToken).ConfigureAwait(false);
        if (!contract.IsBillable)
        {
            throw BillingErrors.ContractNotBillable();
        }

        if (!PrjBillingVocabulary.BillsMilestones(contract.BillingModel))
        {
            throw BillingErrors.ModelNotAllowed(contract.BillingModel);
        }

        BillingBook.EnsureOpen(project);
        var milestone = (await milestones.ListAsync(m => m.Id == request.MilestoneId && m.ProjectId == project.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw PrjErrors.MilestoneNotFound();
        if (!milestone.IsCompleted)
        {
            throw BillingErrors.MilestoneNotCompleted();
        }

        if (milestone.IsBilled && milestone.InvoiceId is not null)
        {
            throw BillingErrors.MilestoneAlreadyBilled();
        }

        var amount = milestone.BillingAmount > 0m ? CostFigures.Amount(milestone.BillingAmount) : CostFigures.Amount(project.ContractValue * milestone.BillingPercentage / 100m);
        if (amount <= 0m)
        {
            throw BillingErrors.MilestoneNoAmount();
        }

        var line = new InvoiceLineDraft($"{project.ProjectNumber} {project.Name} - milestone {milestone.Name}", 1m, amount, request.TaxRate.Value!.Value);
        var currency = string.IsNullOrEmpty(project.Currency) ? "EUR" : project.Currency;
        var invoice = await invoicer.IssueAsync(project, currency, $"Project {project.ProjectNumber}: Milestone {milestone.Name}", [line], milestone.Id, contract: null, cancellationToken).ConfigureAwait(false);
        milestone.IsBilled = true;
        milestone.InvoiceId = invoice.Id;
        milestones.Update(milestone);
        var billing = new PrjBillingEvent
        {
            ProjectId = project.Id,
            EventType = PrjBillingVocabulary.EventMilestone,
            SourceReferenceId = milestone.Id,
            BillingAmount = amount,
            Status = PrjBillingVocabulary.EventInvoiced,
            InvoiceId = invoice.Id,
        };
        billing.AssignCompany(project.CompanyId);
        await events.AddAsync(billing, cancellationToken).ConfigureAwait(false);
        var withheld = CostFigures.Amount(invoice.TotalNet * BillingRules.EffectiveRetentionPercent(contract) / 100m);
        if (withheld > 0m)
        {
            var entry = new PrjRetentionLedgerEntry
            {
                ProjectId = project.Id,
                BillingContractId = contract.Id,
                EntryType = PrjBillingVocabulary.RetentionWithheld,
                Amount = withheld,
                EntryDate = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false),
                Reason = $"Milestone {milestone.Name}",
            };
            entry.AssignCompany(project.CompanyId);
            await retention.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        }

        await journal.RecordAsync(
            project,
            "billing_drafted",
            $"Draft invoice for milestone billing of {amount.ToString("0.00", CultureInfo.InvariantCulture)}",
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["invoice_id"] = invoice.Id, ["amount"] = amount, ["billed_at"] = clock.GetUtcNow().UtcDateTime },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await invoicer.RefreshRevenueAsync(project, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return InvoiceDraftDto.From(invoice, project.Id);
    }
}
