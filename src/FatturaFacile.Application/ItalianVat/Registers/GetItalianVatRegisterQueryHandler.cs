// <copyright file="GetItalianVatRegisterQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ItalianVat.Sections;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Registers;

/// <summary>
/// Handles <see cref="GetItalianVatRegisterQuery"/>: lines in protocol order with the totals per rate and per nature.
/// </summary>
/// <param name="provider">The sectional provider.</param>
/// <param name="entries">The register line repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetItalianVatRegisterQueryHandler(ItalianVatSectionProvider provider, IRepository<ItalianVatRegisterEntry> entries, IMapper mapper)
    : IRequestHandler<GetItalianVatRegisterQuery, ItalianVatRegisterDto>
{
    /// <inheritdoc/>
    public Task<ItalianVatRegisterDto> Handle(GetItalianVatRegisterQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ItalianVatRegisterSumDto Sum(IReadOnlyCollection<ItalianVatRegisterEntry> lines) => new(
        lines.Sum(e => e.TaxableAmount),
        lines.Sum(e => e.VatAmount),
        lines.Sum(e => e.DeductibleVat),
        lines.Sum(e => e.NonDeductibleVat),
        lines.Sum(e => e.GrossAmount));

    private async Task<ItalianVatRegisterDto> HandleCoreAsync(GetItalianVatRegisterQuery query, CancellationToken cancellationToken)
    {
        var section = await provider.FindAsync(query.SectionId, cancellationToken).ConfigureAwait(false);
        var sectionId = section.Id;
        var from = query.From!.Value;
        var to = query.To!.Value;
        var found = await entries.ListAsync(e => e.SectionId == sectionId && e.EntryDate >= from && e.EntryDate <= to, cancellationToken).ConfigureAwait(false);
        List<ItalianVatRegisterEntry> lines = [.. found.OrderBy(e => e.Year).ThenBy(e => e.ProtocolNumber)];
        var byRate = lines
            .Where(e => e.VatNature is null)
            .GroupBy(e => ItalianVatMoney.Round2(e.VatRate))
            .OrderBy(g => g.Key)
            .Select(g => new ItalianVatRateTotalDto(g.Key, g.Count(), g.Sum(e => e.TaxableAmount), g.Sum(e => e.VatAmount), g.Sum(e => e.DeductibleVat), g.Sum(e => e.NonDeductibleVat)));
        var byNature = lines
            .Where(e => e.VatNature is not null)
            .GroupBy(e => e.VatNature!, StringComparer.Ordinal)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(g => new ItalianVatNatureTotalDto(g.Key, g.Count(), g.Sum(e => e.TaxableAmount), g.Sum(e => e.VatAmount), g.Sum(e => e.DeductibleVat), g.Sum(e => e.NonDeductibleVat)));
        return new ItalianVatRegisterDto(
            new ItalianVatRegisterSectionDto(section.Id, section.Code, section.Name, section.RegisterType),
            [.. lines.Select(mapper.Map<ItalianVatRegisterEntryDto>)],
            [.. byRate],
            [.. byNature],
            Sum(lines));
    }
}
