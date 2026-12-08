// <copyright file="RegisterItalianVatReceiptsByRateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ItalianVat.Registers;
using FatturaFacile.Application.ItalianVat.Sections;
using FatturaFacile.Domain.ItalianVat;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Receipts;

/// <summary>
/// Handles <see cref="RegisterItalianVatReceiptsByRateCommand"/>.
/// </summary>
/// <param name="sections">The sectional provider.</param>
/// <param name="recorder">The register recorder.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RegisterItalianVatReceiptsByRateCommandHandler(
    ItalianVatSectionProvider sections,
    ItalianVatRegisterRecorder recorder,
    IMapper mapper) : IRequestHandler<RegisterItalianVatReceiptsByRateCommand, IReadOnlyList<ItalianVatRegisterEntryDto>>
{
    private const decimal Full = 100m;

    /// <inheritdoc/>
    public Task<IReadOnlyList<ItalianVatRegisterEntryDto>> Handle(RegisterItalianVatReceiptsByRateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ItalianVatRegisterEntryDto>> HandleCoreAsync(RegisterItalianVatReceiptsByRateCommand command, CancellationToken cancellationToken)
    {
        var section = await sections.ResolveAsync(command.SectionId, ItalianVatVocabulary.Receipts, cancellationToken).ConfigureAwait(false);
        var day = command.EntryDate!.Value;
        var entries = new List<ItalianVatRegisterEntryDto>(command.Lines!.Count);
        foreach (var line in command.Lines)
        {
            var rate = ItalianVatMoney.Round2(line.Rate!.Value);
            var gross = ItalianVatMoney.Round2(line.Gross!.Value);
            var taxable = ItalianVatMoney.Round2(gross * Full / (Full + rate));
            var input = new ItalianVatRegisterInput(day, taxable, ItalianVatReceiptsDocument.For(day))
            {
                VatRate = rate,
                VatAmount = ItalianVatMoney.Round2(gross - taxable),
                VatNature = line.Nature,
            };
            var entry = await recorder.RecordAsync(section, input, cancellationToken).ConfigureAwait(false);
            entries.Add(mapper.Map<ItalianVatRegisterEntryDto>(entry));
        }

        return entries;
    }
}
