// <copyright file="ItalianVatRegisterRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ItalianVat.Deduction;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ItalianVat.Registers;

/// <summary>
/// Records a document in a sales, purchases or receipts sectional (Laravel "VatRegisterService::record"). Call it inside a
/// transaction.
/// </summary>
/// <param name="entries">The register line repository.</param>
/// <param name="numbering">The numbering.</param>
/// <param name="proRata">The pro-rata provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ItalianVatRegisterRecorder(
    IRepository<ItalianVatRegisterEntry> entries,
    ItalianVatNumbering numbering,
    ItalianVatProRataProvider proRata,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Records the document and saves the line.
    /// </summary>
    /// <param name="section">The sectional.</param>
    /// <param name="input">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The line.</returns>
    public Task<ItalianVatRegisterEntry> RecordAsync(ItalianVatSection section, ItalianVatRegisterInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(section);
        ArgumentNullException.ThrowIfNull(input);
        return RecordCoreAsync(section, input, cancellationToken);
    }

    private async Task<ItalianVatRegisterEntry> RecordCoreAsync(ItalianVatSection section, ItalianVatRegisterInput input, CancellationToken cancellationToken)
    {
        if (section.IsGoodsRegister)
        {
            throw ItalianVatRefusals.GoodsRegister();
        }

        if (!section.IsActive)
        {
            throw ItalianVatRefusals.Inactive(section.Code);
        }

        var kind = string.IsNullOrEmpty(input.Document.DocumentKind)
            ? section.DocumentKind ?? ItalianVatVocabulary.KindOrdinary
            : input.Document.DocumentKind;
        var needsProRata = input is { ApplyProRata: true, DeductionPercentage: null }
            && string.Equals(section.RegisterType, ItalianVatVocabulary.Purchases, StringComparison.Ordinal);
        int? percentage = needsProRata
            ? await proRata.PercentageForAsync(input.EntryDate.Year, cancellationToken).ConfigureAwait(false)
            : null;
        var amounts = ItalianVatAmountCalculator.Compute(section.RegisterType, kind, input, percentage);
        var protocol = await numbering.ReserveAsync(section, input.EntryDate, cancellationToken).ConfigureAwait(false);
        var entry = new ItalianVatRegisterEntry(section, protocol, input.Document with { DocumentKind = kind }, amounts);
        await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return entry;
    }
}
