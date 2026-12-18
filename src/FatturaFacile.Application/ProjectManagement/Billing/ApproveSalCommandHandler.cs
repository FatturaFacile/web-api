// <copyright file="ApproveSalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>
/// Handles <see cref="ApproveSalCommand"/>: records the customer approval and invoices the certificate. The invoice carries the
/// progress line and the advance deduction line and the wording of the jurisdiction (FatturaPA DatiSAL / DatiContratto data for
/// Italy, Akontorechnung / Schlussabrechnung for Switzerland). The guarantee retention enters the retention ledger and the final
/// certificate completes the contract.
/// </summary>
/// <param name="projects">The projects.</param>
/// <param name="access">The management rights.</param>
/// <param name="book">The billing contracts.</param>
/// <param name="sals">The SAL certificates of a project.</param>
/// <param name="certificates">The certificate store.</param>
/// <param name="contracts">The contract store.</param>
/// <param name="invoicer">The invoice engine.</param>
/// <param name="wording">The wording of the invoices.</param>
/// <param name="events">The billing events.</param>
/// <param name="retention">The retention ledger.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class ApproveSalCommandHandler(
    ProjectBook projects,
    PrjAccess access,
    BillingBook book,
    SalBook sals,
    IRepository<PrjSalCertificate> certificates,
    IRepository<PrjBillingContract> contracts,
    BillingInvoicer invoicer,
    BillingWording wording,
    IRepository<PrjBillingEvent> events,
    IRepository<PrjRetentionLedgerEntry> retention,
    PrjJournal journal,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IRequestHandler<ApproveSalCommand, SalCertificateDto>
{
    /// <inheritdoc/>
    public Task<SalCertificateDto> Handle(ApproveSalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SalCertificateDto> HandleCoreAsync(ApproveSalCommand request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        var contract = await book.RequireAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var sal = await sals.RequireAsync(project.Id, request.SalId, cancellationToken).ConfigureAwait(false);
        BillingBook.EnsureBillable(project, contract, PrjBillingVocabulary.BillsProgress);
        if (!PrjBillingVocabulary.OpenSalStatuses.Contains(sal.Status, StringComparer.Ordinal))
        {
            throw BillingErrors.SalInvalidTransition(sal.Status);
        }

        var taxRate = request.TaxRate.Value!.Value;
        var label = $"{project.ProjectNumber} {project.Name}";
        sal.CustomerApprovedAt = clock.GetUtcNow().UtcDateTime;
        sal.CustomerApprovedBy = request.ApprovedBy.Value;
        var lines = new List<InvoiceLineDraft>
        {
            new(await wording.ProgressLineAsync(contract, sal, label, cancellationToken).ConfigureAwait(false), 1m, sal.CurrentPeriodGrossSal, taxRate),
        };
        if (sal.AdvanceDeductionAmount > 0m)
        {
            lines.Add(new InvoiceLineDraft(await wording.AdvanceLineAsync(contract, sal, cancellationToken).ConfigureAwait(false), 1m, -sal.AdvanceDeductionAmount, taxRate));
        }

        var notes = await wording.SalNotesAsync(contract, sal, label, cancellationToken).ConfigureAwait(false);
        var invoice = await invoicer.IssueAsync(project, contract.CurrencyCode, notes, lines, milestoneId: null, contract, cancellationToken).ConfigureAwait(false);
        sal.Status = PrjBillingVocabulary.SalInvoiced;
        sal.SalesInvoiceId = invoice.Id;
        certificates.Update(sal);
        var billing = new PrjBillingEvent
        {
            ProjectId = project.Id,
            EventType = PrjBillingVocabulary.EventSal,
            SourceReferenceId = sal.Id,
            BillingAmount = sal.InvoiceAmount,
            Status = PrjBillingVocabulary.EventInvoiced,
            InvoiceId = invoice.Id,
        };
        billing.AssignCompany(project.CompanyId);
        await events.AddAsync(billing, cancellationToken).ConfigureAwait(false);
        if (sal.GuaranteeRetentionWithheld > 0m)
        {
            var entry = new PrjRetentionLedgerEntry
            {
                ProjectId = project.Id,
                BillingContractId = contract.Id,
                SalCertificateId = sal.Id,
                EntryType = PrjBillingVocabulary.RetentionWithheld,
                Amount = sal.GuaranteeRetentionWithheld,
                EntryDate = sal.PeriodEndDate,
                Reason = string.Create(CultureInfo.InvariantCulture, $"SAL {sal.SalNumber}"),
                BillingEventId = billing.Id,
            };
            entry.AssignCompany(project.CompanyId);
            await retention.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        }

        if (sal.IsFinal)
        {
            contract.BillingStatus = PrjBillingVocabulary.ContractCompleted;
            contract.Version++;
            contracts.Update(contract);
        }

        await journal.RecordAsync(
            project,
            "sal_invoiced",
            string.Create(CultureInfo.InvariantCulture, $"SAL {sal.SalNumber} approved and invoiced"),
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["invoice_id"] = invoice.Id, ["net_billable_amount"] = sal.NetBillableAmount },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await invoicer.RefreshRevenueAsync(project, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SalCertificateDto.From(sal);
    }
}
