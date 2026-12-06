// <copyright file="SaveProvisionRatesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Handles <see cref="SaveProvisionRatesCommand"/>: one rate row per bucket key, created or updated.
/// </summary>
/// <param name="guard">The credit manager guard.</param>
/// <param name="rates">The rates of the tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveProvisionRatesCommandHandler(
    CreditManagerGuard guard,
    IRepository<ReceivableProvisionRate> rates,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveProvisionRatesCommand, IReadOnlyDictionary<string, string>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, string>> Handle(SaveProvisionRatesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<string, string>> HandleCoreAsync(SaveProvisionRatesCommand request, CancellationToken cancellationToken)
    {
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var stored = (await rates.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false))
            .GroupBy(r => r.BucketKey, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
        var result = stored.ToDictionary(pair => pair.Key, pair => pair.Value.RatePercent, StringComparer.Ordinal);
        var submitted = request.Rates.Value ?? new Dictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var bucket in ReceivableAgingReader.Engine().Buckets)
        {
            if (!submitted.TryGetValue(bucket.Key, out var raw))
            {
                continue;
            }

            var rate = ReceivablesMath.Round(raw);
            if (stored.TryGetValue(bucket.Key, out var existing))
            {
                existing.ChangeRate(rate);
                rates.Update(existing);
            }
            else
            {
                await rates.AddAsync(new ReceivableProvisionRate(bucket.Key, rate), cancellationToken).ConfigureAwait(false);
            }

            result[bucket.Key] = rate;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result.ToDictionary(pair => pair.Key, pair => ReceivablesText.Money(pair.Value), StringComparer.Ordinal);
    }
}
