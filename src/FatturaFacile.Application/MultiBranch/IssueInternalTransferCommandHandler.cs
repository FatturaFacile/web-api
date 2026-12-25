// <copyright file="IssueInternalTransferCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.ItalianVat;
using FatturaFacile.Application.ItalianVat.Registers;
using FatturaFacile.Application.ItalianVat.Sections;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="IssueInternalTransferCommand"/>: numbers the invoice and books it in the sales and purchases registers.</summary>
/// <param name="transfers">The transfers.</param>
/// <param name="activities">The separate activities.</param>
/// <param name="branches">The branches.</param>
/// <param name="scope">The company and branch scope.</param>
/// <param name="jurisdiction">The jurisdiction of the tenant.</param>
/// <param name="allocator">The number allocator.</param>
/// <param name="sections">The VAT sectionals.</param>
/// <param name="recorder">The VAT register recorder.</param>
/// <param name="views">The transfer views.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class IssueInternalTransferCommandHandler(
    IRepository<Art36InternalTransfer> transfers,
    IRepository<SeparateVatActivityArt36> activities,
    IRepository<Branch> branches,
    ICompanyBranchProvider scope,
    MultiBranchJurisdiction jurisdiction,
    BranchNumberAllocator allocator,
    ItalianVatSectionProvider sections,
    ItalianVatRegisterRecorder recorder,
    InternalTransferViews views,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<IssueInternalTransferCommand, InternalTransferDto>
{
    private const string SourceType = "art36_transfer";
    private const string SelfInvoice = "self_invoice";

    /// <inheritdoc/>
    public Task<InternalTransferDto> Handle(IssueInternalTransferCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void EnsureAmounts(IssueInternalTransferCommand request, decimal taxable, decimal rate)
    {
        if (request.FromActivityId == request.ToActivityId)
        {
            throw MultiBranchErrors.SameActivity();
        }

        if (taxable <= 0m)
        {
            throw MultiBranchErrors.AmountInvalid();
        }

        if (rate is <= 0m or > 100m)
        {
            throw MultiBranchErrors.VatRateInvalid();
        }
    }

    private async Task<InternalTransferDto> HandleCoreAsync(IssueInternalTransferCommand request, CancellationToken cancellationToken)
    {
        if (await jurisdiction.IsSwissAsync(cancellationToken).ConfigureAwait(false))
        {
            throw MultiBranchErrors.Art36NotApplicable();
        }

        var taxable = ItalianVatMoney.Round2(request.TaxableAmount!.Value);
        var rate = ItalianVatMoney.Round2(request.VatRate!.Value);
        EnsureAmounts(request, taxable, rate);
        var from = await ActivityAsync(request.FromActivityId!.Value, "from_activity_id", cancellationToken).ConfigureAwait(false);
        var to = await ActivityAsync(request.ToActivityId!.Value, "to_activity_id", cancellationToken).ConfigureAwait(false);
        if (!from.IsActive || !to.IsActive)
        {
            throw MultiBranchErrors.ActivityInactive();
        }

        var branch = await BranchAsync(request.BranchId, from.Id, cancellationToken).ConfigureAwait(false);
        var date = request.TransferDate!.Value;
        var sequenceId = await allocator.FindAsync(branch.Id, SequenceDocumentTypes.InternalTransferInvoice, date.Year, from.Id, cancellationToken).ConfigureAwait(false);
        var number = await allocator.AllocateAsync(sequenceId, date, cancellationToken).ConfigureAwait(false);
        var percentage = ItalianVatMoney.Round2(Math.Clamp(to.ProRataDeductionPct, 0m, 100m));
        var vat = ItalianVatMoney.Round2(taxable * rate / 100m);
        var transfer = new Art36InternalTransfer
        {
            FromActivityId = from.Id,
            ToActivityId = to.Id,
            BranchId = branch.Id,
            SequenceId = number.SequenceId,
            DocumentNumber = number.FormattedNumber,
            TransferDate = date,
            Description = request.Description!.Trim(),
            TaxableAmount = taxable,
            VatRate = rate,
            VatAmount = vat,
            DeductionPercentage = percentage,
            DeductibleVat = ItalianVatMoney.Round2(vat * percentage / 100m),
        };

        var document = new ItalianVatDocumentDetails(
            SelfInvoice,
            date,
            number.FormattedNumber,
            number.DocumentTypeCode,
            CounterpartyName: to.Description,
            SourceType: SourceType,
            SourceId: transfer.Id,
            BranchId: branch.Id,
            SeparateVatActivityArt36Id: from.Id,
            Notes: transfer.Description);
        var sales = await SectionAsync(ItalianVatVocabulary.Sales, SelfInvoice, cancellationToken).ConfigureAwait(false);
        var purchases = await SectionAsync(ItalianVatVocabulary.Purchases, ItalianVatVocabulary.KindOrdinary, cancellationToken).ConfigureAwait(false);
        var output = await recorder.RecordAsync(sales, new ItalianVatRegisterInput(date, taxable, document) { VatRate = rate }, cancellationToken).ConfigureAwait(false);
        var received = document with { DocumentKind = ItalianVatVocabulary.KindOrdinary, CounterpartyName = from.Description, SeparateVatActivityArt36Id = to.Id };
        var input = await recorder.RecordAsync(
            purchases,
            new ItalianVatRegisterInput(date, taxable, received) { VatRate = rate, DeductionPercentage = percentage, NonDeductibleReason = ItalianVatVocabulary.ReasonProRata },
            cancellationToken).ConfigureAwait(false);
        transfer.SalesRegisterEntryId = output.Id;
        transfer.PurchaseRegisterEntryId = input.Id;

        await transfers.AddAsync(transfer, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var completed = await views.CompleteAsync([mapper.Map<InternalTransferDto>(transfer)], cancellationToken).ConfigureAwait(false);
        return completed[0];
    }

    private async Task<SeparateVatActivityArt36> ActivityAsync(Guid id, string field, CancellationToken cancellationToken) =>
        await activities.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
        ?? throw RequestValidationException.ForField(field, $"The selected {field.Replace('_', ' ')} is invalid.");

    private async Task<Branch> BranchAsync(Guid? branchId, Guid activityId, CancellationToken cancellationToken)
    {
        if (branchId is { } id)
        {
            var named = await branches.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw RequestValidationException.ForField("branch_id", "The selected branch id is invalid.");
            return named.IsActive ? named : throw MultiBranchErrors.BranchRequiredForTransfer();
        }

        var linked = await branches.ListAsync(b => b.IsActive && b.SeparateVatActivityArt36Id == activityId, cancellationToken).ConfigureAwait(false);
        return linked.Where(b => scope.Branches.CanAccess(b.Id)).OrderByDescending(b => b.IsHeadquarters).ThenBy(b => b.BranchCode, StringComparer.Ordinal).FirstOrDefault()
            ?? throw MultiBranchErrors.BranchRequiredForTransfer();
    }

    private async Task<ItalianVatSection> SectionAsync(string registerType, string documentKind, CancellationToken cancellationToken)
    {
        var active = (await sections.ListAsync(registerType, cancellationToken).ConfigureAwait(false)).Where(s => s.IsActive).ToList();
        return active.Find(s => string.Equals(s.DocumentKind, documentKind, StringComparison.Ordinal))
            ?? active.FirstOrDefault()
            ?? throw MultiBranchErrors.VatSectionMissing();
    }
}
