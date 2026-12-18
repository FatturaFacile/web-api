// <copyright file="BillProjectMilestoneCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>
/// Handles <see cref="BillProjectMilestoneCommand"/>: the milestone must be completed and not billed yet. The amount is the billing amount of
/// the milestone, else its percentage of the value of the project; the invoice is in the currency of the project and carries no retention.
/// A project that has a billing contract is billed through it.
/// </summary>
/// <param name="projects">The projects.</param>
/// <param name="access">The management rights.</param>
/// <param name="book">The billing contracts.</param>
/// <param name="milestones">The milestones.</param>
/// <param name="invoicer">The invoice engine.</param>
/// <param name="events">The billing events.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class BillProjectMilestoneCommandHandler(
    ProjectBook projects,
    PrjAccess access,
    BillingBook book,
    IRepository<PrjMilestone> milestones,
    BillingInvoicer invoicer,
    IRepository<PrjBillingEvent> events,
    PrjJournal journal,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IRequestHandler<BillProjectMilestoneCommand, InvoiceDraftDto>
{
    /// <inheritdoc/>
    public Task<InvoiceDraftDto> Handle(BillProjectMilestoneCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InvoiceDraftDto> HandleCoreAsync(BillProjectMilestoneCommand request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        BillingBook.EnsureOpen(project);
        if (await book.FindAsync(project.Id, cancellationToken).ConfigureAwait(false) is not null)
        {
            throw BillingErrors.ContractExists();
        }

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
