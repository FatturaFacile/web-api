// <copyright file="RegisterItalianVatVentilationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ItalianVat.Registers;
using FatturaFacile.Application.ItalianVat.Sections;
using FatturaFacile.Application.Ledger;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Receipts;

/// <summary>
/// Handles <see cref="RegisterItalianVatVentilationCommand"/>.
/// </summary>
/// <param name="sections">The sectional provider.</param>
/// <param name="ventilations">The ventilation repository.</param>
/// <param name="recorder">The register recorder.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RegisterItalianVatVentilationCommandHandler(
    ItalianVatSectionProvider sections,
    IRepository<ItalianVatVentilation> ventilations,
    ItalianVatRegisterRecorder recorder,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<RegisterItalianVatVentilationCommand, ItalianVatVentilatedTakingsDto>
{
    /// <inheritdoc/>
    public Task<ItalianVatVentilatedTakingsDto> Handle(RegisterItalianVatVentilationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatVentilatedTakingsDto> HandleCoreAsync(RegisterItalianVatVentilationCommand command, CancellationToken cancellationToken)
    {
        var takings = command.GrossTakings!.Value;
        var basis = command.PurchaseBasis!;
        var result = ItalianVatVentilationCalculator.Ventilate(takings, basis);
        var section = await sections.ResolveAsync(command.SectionId, ItalianVatVocabulary.Receipts, cancellationToken).ConfigureAwait(false);
        var day = command.EntryDate!.Value;
        var now = clock.UtcNow;
        var content = new ItalianVatVentilationContent(
            ItalianVatMoney.Round2(takings),
            ItalianVatJson.Write(basis),
            ItalianVatJson.Write(result.Lines),
            result.TotalTaxable,
            result.TotalVat);
        var ventilation = new ItalianVatVentilation(day, content, now);
        await ventilations.AddAsync(ventilation, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var entries = new List<ItalianVatRegisterEntryDto>(result.Lines.Count);
        foreach (var line in result.Lines)
        {
            var document = ItalianVatReceiptsDocument.For(day) with
            {
                SourceType = ItalianVatVocabulary.SourceVentilation,
                SourceId = ventilation.Id,
                Notes = $"Ventilation {ItalianVatMoney.Text(line.Share)}%",
            };
            var input = new ItalianVatRegisterInput(day, line.Taxable, document) { VatRate = line.Rate, VatAmount = line.Vat, VatNature = line.Nature };
            var entry = await recorder.RecordAsync(section, input, cancellationToken).ConfigureAwait(false);
            entries.Add(mapper.Map<ItalianVatRegisterEntryDto>(entry));
        }

        var dto = new ItalianVatVentilationDto(
            ventilation.Id,
            day,
            ventilation.GrossTakings,
            basis,
            result.Lines,
            ventilation.TotalTaxable,
            ventilation.TotalVat,
            LedgerDateFormat.Instant(now)!);
        return new ItalianVatVentilatedTakingsDto(dto, entries);
    }
}
