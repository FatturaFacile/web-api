// <copyright file="ImportExchangeRatesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxEngine;
using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Handles <see cref="ImportExchangeRatesCommand"/>.</summary>
/// <param name="rates">The rates.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ImportExchangeRatesCommandHandler(IRepository<TaxEngineExchangeRate> rates, IUnitOfWork unitOfWork)
    : IRequestHandler<ImportExchangeRatesCommand, ExchangeRatesStoredDto>
{
    /// <inheritdoc/>
    public Task<ExchangeRatesStoredDto> Handle(ImportExchangeRatesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExchangeRatesStoredDto> HandleCoreAsync(ImportExchangeRatesCommand request, CancellationToken cancellationToken)
    {
        var entries = request.Rates!;
        var days = entries.Select(e => e.RateDate!.Value).Distinct().ToList();
        var stored = await rates.ListAsync(r => days.Contains(r.RateDate), cancellationToken).ConfigureAwait(false);
        var byKey = stored.ToDictionary(r => (r.RateDate, r.Currency));
        foreach (var entry in entries)
        {
            var key = (Day: entry.RateDate!.Value, Currency: entry.Currency!.ToUpperInvariant());
            var rate = Math.Round(entry.RatePerEur!.Value, 6, MidpointRounding.AwayFromZero);
            if (byKey.TryGetValue(key, out var row))
            {
                row.RatePerEur = rate;
                rates.Update(row);
            }
            else
            {
                row = new TaxEngineExchangeRate { RateDate = key.Day, Currency = key.Currency, RatePerEur = rate };
                byKey.Add(key, row);
                await rates.AddAsync(row, cancellationToken).ConfigureAwait(false);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ExchangeRatesStoredDto(entries.Count);
    }
}
