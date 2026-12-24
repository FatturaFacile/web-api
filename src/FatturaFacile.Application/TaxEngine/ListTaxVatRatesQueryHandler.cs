// <copyright file="ListTaxVatRatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxEngine;
using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Handles <see cref="ListTaxVatRatesQuery"/>; a code of the company replaces the shared code with the same string.</summary>
/// <param name="codes">The codes.</param>
/// <param name="intervals">The rate intervals.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListTaxVatRatesQueryHandler(IRepository<TaxEngineVatCode> codes, IRepository<TaxEngineVatRateInterval> intervals, IMapper mapper)
    : IRequestHandler<ListTaxVatRatesQuery, IReadOnlyList<TaxVatRateCodeDto>>
{
    private static readonly string[] Languages = ["it", "de", "fr", "en"];

    /// <inheritdoc/>
    public Task<IReadOnlyList<TaxVatRateCodeDto>> Handle(ListTaxVatRatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool InCountry(string country, string filter) =>
        filter.ToUpperInvariant() is var wanted && (string.Equals(wanted, "EU", StringComparison.Ordinal) || string.Equals(wanted, "EU-27", StringComparison.Ordinal))
            ? EuMemberStates.Contains(country)
            : string.Equals(country, wanted, StringComparison.Ordinal);

    private async Task<IReadOnlyList<TaxVatRateCodeDto>> HandleCoreAsync(ListTaxVatRatesQuery request, CancellationToken cancellationToken)
    {
        var language = TaxDeterminationService.RequestLocale().Language;
        DateOnly? day = string.IsNullOrEmpty(request.OnDate) ? null : DateOnly.ParseExact(request.OnDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var all = await codes.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var history = (await intervals.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToLookup(i => i.VatCodeId);

        var effective = all.GroupBy(c => c.Code, StringComparer.Ordinal).Select(g => g.OrderBy(c => c.TenantId is null).First());
        var rows = new List<TaxVatRateCodeDto>();
        foreach (var code in effective.OrderBy(c => c.Country, StringComparer.Ordinal).ThenBy(c => c.Code, StringComparer.Ordinal))
        {
            if ((!string.IsNullOrEmpty(request.Country) && !InCountry(code.Country, request.Country))
                || (!string.IsNullOrEmpty(request.Category) && !string.Equals(code.Category, request.Category, StringComparison.Ordinal)))
            {
                continue;
            }

            var names = TaxTexts.Map(code.Names);
            var wordings = TaxTexts.Map(code.Wordings);
            var name = TaxTexts.Pick(names, language) ?? code.Code;
            if (!string.IsNullOrEmpty(request.Search) && !(code.Code + " " + name).Contains(request.Search, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var ordered = history[code.Id].OrderBy(i => i.ValidFrom).ToList();
            var active = day is { } on ? ordered.Find(i => i.ValidFrom <= on && (i.ValidTo is null || i.ValidTo >= on)) : null;
            if (day is not null && active is null)
            {
                continue;
            }

            rows.Add(new TaxVatRateCodeDto(
                code.Id,
                code.Code,
                code.Country,
                code.Category,
                code.IsActive,
                code.TenantId is null,
                name,
                TaxTexts.Pick(wordings, language),
                Languages
                    .Where(l => names.ContainsKey(l) || wordings.ContainsKey(l))
                    .Select(l => new TaxVatRateTextDto(l, names.GetValueOrDefault(l), wordings.GetValueOrDefault(l))).ToList(),
                active?.Rate,
                [.. ordered.Select(mapper.Map<TaxVatRateIntervalRowDto>)]));
        }

        return rows;
    }
}
