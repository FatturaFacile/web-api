// <copyright file="CreateSalCertificateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>
/// Handles <see cref="CreateSalCertificateCommand"/>: one certificate is open at a time, so the previous figures are those of the
/// last live certificate; the amounts come from <see cref="SalCalculator"/> and the retention from the contract. The advance
/// recouped of the contract follows the live certificates.
/// </summary>
/// <param name="projects">The projects.</param>
/// <param name="access">The management rights.</param>
/// <param name="book">The billing contracts.</param>
/// <param name="certificates">The SAL certificates.</param>
/// <param name="contracts">The contract store.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateSalCertificateCommandHandler(
    ProjectBook projects,
    PrjAccess access,
    BillingBook book,
    IRepository<PrjSalCertificate> certificates,
    IRepository<PrjBillingContract> contracts,
    PrjJournal journal,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateSalCertificateCommand, SalCertificateDto>
{
    /// <inheritdoc/>
    public Task<SalCertificateDto> Handle(CreateSalCertificateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SalCertificateDto> HandleCoreAsync(CreateSalCertificateCommand request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        var contract = await book.RequireAsync(project.Id, cancellationToken).ConfigureAwait(false);
        BillingBook.EnsureBillable(project, contract, PrjBillingVocabulary.BillsProgress);
        var live = await certificates.ListAsync(s => s.BillingContractId == contract.Id && s.Status != PrjBillingVocabulary.SalCancelled, cancellationToken).ConfigureAwait(false);
        if (live.Any(s => PrjBillingVocabulary.OpenSalStatuses.Contains(s.Status, StringComparer.Ordinal)))
        {
            throw BillingErrors.SalOpenExists();
        }

        var last = live.OrderByDescending(s => s.SalNumber).FirstOrDefault();
        if (last is { IsFinal: true })
        {
            throw BillingErrors.SalAlreadyFinal();
        }

        var cumulative = request.CumulativeCompletionPercent.Value!.Value;
        var figures = SalCalculator.Compute(
            contract.ContractTotalValue,
            cumulative,
            last?.CumulativeCompletionPercent ?? 0m,
            last?.CumulativeGrossEarnedValue ?? 0m,
            contract.AdvanceTotal(),
            await book.AdvanceRecoupedAsync(contract, cancellationToken).ConfigureAwait(false),
            BillingRules.EffectiveRetentionPercent(contract)) ?? throw BillingErrors.CompletionNotAdvancing();
        var sal = new PrjSalCertificate
        {
            ProjectId = project.Id,
            BillingContractId = contract.Id,
            SalNumber = (last?.SalNumber ?? 0) + 1,
            PeriodStartDate = request.PeriodStartDate.Value!.Value,
            PeriodEndDate = request.PeriodEndDate.Value!.Value,
            PreviousCompletionPercent = Math.Round(last?.CumulativeCompletionPercent ?? 0m, 4, MidpointRounding.AwayFromZero),
            CumulativeCompletionPercent = Math.Round(cumulative, 4, MidpointRounding.AwayFromZero),
            CumulativeGrossEarnedValue = figures.CumulativeGrossEarnedValue,
            PreviousSalCumulativeBilled = last?.CumulativeGrossEarnedValue ?? 0m,
            CurrentPeriodGrossSal = figures.CurrentPeriodGrossSal,
            AdvanceDeductionAmount = figures.AdvanceDeductionAmount,
            GuaranteeRetentionWithheld = figures.GuaranteeRetentionWithheld,
            InvoiceAmount = figures.InvoiceAmount,
            NetBillableAmount = figures.NetBillableAmount,
            IsFinal = figures.IsFinal,
            Status = PrjBillingVocabulary.SalDraft,
            Notes = request.Notes.Value,
        };
        sal.AssignCompany(project.CompanyId);
        await certificates.AddAsync(sal, cancellationToken).ConfigureAwait(false);
        contract.AdvanceRecoupedAmount = Math.Round(live.Sum(s => s.AdvanceDeductionAmount) + figures.AdvanceDeductionAmount, 2, MidpointRounding.AwayFromZero);
        contracts.Update(contract);
        await journal.RecordAsync(
            project,
            "sal_created",
            string.Create(CultureInfo.InvariantCulture, $"SAL {sal.SalNumber} drafted at {sal.CumulativeCompletionPercent:0.####}%"),
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["current_period_gross_sal"] = sal.CurrentPeriodGrossSal,
                ["advance_deduction_amount"] = sal.AdvanceDeductionAmount,
                ["guarantee_retention_withheld"] = sal.GuaranteeRetentionWithheld,
                ["net_billable_amount"] = sal.NetBillableAmount,
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SalCertificateDto.From(sal);
    }
}
