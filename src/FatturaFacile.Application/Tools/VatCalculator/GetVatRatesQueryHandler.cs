// <copyright file="GetVatRatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxEngine;
using MediatR;

namespace FatturaFacile.Application.Tools.VatCalculator;

/// <summary>
/// Handles <see cref="GetVatRatesQuery"/> from the time-versioned VAT codes of the tax engine, so that no rate is written in
/// the code of the calculators; a code of the company replaces the shared code with the same string. The zero rate is always
/// offered.
/// </summary>
/// <param name="codes">The VAT codes.</param>
/// <param name="intervals">The rate intervals.</param>
/// <param name="clock">The clock.</param>
public sealed class GetVatRatesQueryHandler(
    IRepository<TaxEngineVatCode> codes,
    IRepository<TaxEngineVatRateInterval> intervals,
    IDateTimeProvider clock) : IRequestHandler<GetVatRatesQuery, VatRatesDto>
{
    /// <inheritdoc/>
    public Task<VatRatesDto> Handle(GetVatRatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.OnDate ?? DateOnly.FromDateTime(clock.UtcNow), cancellationToken);
    }

    private async Task<VatRatesDto> HandleCoreAsync(DateOnly day, CancellationToken cancellationToken)
    {
        var all = await codes.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var history = (await intervals.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToLookup(i => i.VatCodeId);
        var effective = all
            .GroupBy(c => c.Code, StringComparer.Ordinal)
            .Select(g => g.OrderBy(c => c.TenantId is null).First())
            .Where(c => c.IsActive)
            .ToList();

        List<VatCountryDto> countries = [];
        foreach (var country in ToolCountries.All)
        {
            List<decimal> rates =
            [
                .. effective
                    .Where(c => string.Equals(c.Country, country, StringComparison.Ordinal))
                    .SelectMany(c => history[c.Id].Where(i => i.ValidFrom <= day && (i.ValidTo is null || i.ValidTo >= day)).Take(1))
                    .Select(i => i.Rate)
                    .Append(0m)
                    .Distinct()
                    .OrderDescending(),
            ];
            var swiss = string.Equals(country, ToolCountries.Switzerland, StringComparison.Ordinal);
            countries.Add(new VatCountryDto(country, ToolCountries.CurrencyOf(country), swiss, rates));
        }

        return new VatRatesDto(day, countries);
    }
}
