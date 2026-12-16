// <copyright file="RevaluePortfolioCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>
/// Handles <see cref="RevaluePortfolioCommand"/> (Laravel "RevalueSecuritiesPortfolioHandler"): a price for a position that is not open is refused
/// and nothing is changed in that case.
/// </summary>
/// <param name="holdings">The positions.</param>
/// <param name="executor">The query executor.</param>
/// <param name="recorder">The securities ledger.</param>
/// <param name="builder">The overview builder.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class RevaluePortfolioCommandHandler(
    IRepository<FxSecuritiesHolding> holdings,
    IQueryExecutor executor,
    SecurityTransactionRecorder recorder,
    SecuritiesOverviewBuilder builder,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock) : IRequestHandler<RevaluePortfolioCommand, RevalueResultDto>
{
    /// <inheritdoc/>
    public Task<RevalueResultDto> Handle(RevaluePortfolioCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RevalueResultDto> HandleCoreAsync(RevaluePortfolioCommand request, CancellationToken cancellationToken)
    {
        var asOf = request.AsOf.Value ?? DateOnly.FromDateTime(clock.UtcNow);
        var prices = request.Prices.Value ?? new Dictionary<string, decimal>(StringComparer.Ordinal);
        var open = await executor.ToListAsync(holdings.Query().Where(h => h.Status == FxHoldingStatuses.Open), cancellationToken).ConfigureAwait(false);
        var known = open.Select(h => h.Id.ToString()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var unknown = prices.Keys.Where(k => !known.Contains(k)).ToList();
        if (unknown.Count > 0)
        {
            throw FxHedgingErrors.HoldingsNotFound(string.Join(", ", unknown));
        }

        var byId = prices.ToDictionary(p => Guid.Parse(p.Key), p => p.Value);
        var yearEnd = request.RecordYearEnd.Value ?? false;
        foreach (var holding in open)
        {
            if (yearEnd)
            {
                var price = byId.TryGetValue(holding.Id, out var given) ? given : holding.CurrentMarketPrice;
                _ = await recorder.RecordAsync(
                    new SecurityMovement(holding.Id, FxSecurityTransactionTypes.YearEndValuation, asOf, Price: price, Notes: "year_end_valuation"),
                    cancellationToken).ConfigureAwait(false);
                continue;
            }

            if (byId.TryGetValue(holding.Id, out var newPrice))
            {
                holding.CurrentMarketPrice = FxSecuritiesMath.Price(newPrice);
                holding.PriceDate = asOf;
            }

            FxSecuritiesMath.Refresh(holding, asOf);
            holdings.Update(holding);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var overview = await builder.BuildAsync(asOf, cancellationToken).ConfigureAwait(false);
        return new RevalueResultDto
        {
            Revalued = open.Count,
            AsOf = overview.AsOf,
            ReportingCurrency = overview.ReportingCurrency,
            Positions = overview.Positions,
            Totals = overview.Totals,
            ByCurrency = overview.ByCurrency,
            ByAssetClass = overview.ByAssetClass,
            CurrenciesWithoutRate = overview.CurrenciesWithoutRate,
        };
    }
}
