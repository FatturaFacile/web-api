// <copyright file="GetConfidenceBandsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Forecasting;

/// <summary>Handles <see cref="GetConfidenceBandsQuery"/>.</summary>
/// <param name="runs">The stored runs.</param>
public sealed class GetConfidenceBandsQueryHandler(LiquidityRunReader runs) : IRequestHandler<GetConfidenceBandsQuery, ConfidenceBandsDto>
{
    /// <inheritdoc/>
    public Task<ConfidenceBandsDto> Handle(GetConfidenceBandsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConfidenceBandsDto> HandleCoreAsync(GetConfidenceBandsQuery query, CancellationToken cancellationToken)
    {
        var run = await runs.LatestAsync(query.RunId, query.HorizonDays, cancellationToken).ConfigureAwait(false)
            ?? throw ForecastingErrors.RunNotFound();
        var days = ForecastJson.Read<List<DailyProjectionDto>>(run.DailyProjectionsJson);
        return new ConfidenceBandsDto
        {
            RunId = run.Id,
            GeneratedAt = run.GeneratedAt,
            HorizonDays = run.HorizonDays,
            Currency = run.Currency,
            StartingCashBalance = run.StartingCashBalance,
            Dates = [.. days.Select(d => d.Date)],
            P10 = [.. days.Select(d => d.Balance.P10)],
            P50 = [.. days.Select(d => d.Balance.P50)],
            P90 = [.. days.Select(d => d.Balance.P90)],
            StatutoryEvents = [.. days.SelectMany(d => d.StatutoryOutflows)],
            KeyDrivers = ForecastJson.Read<KeyDriversDto>(run.KeyDriversJson),
            WhatIf = run.WhatIfParametersJson is null ? null : ForecastJson.Read<WhatIfDto>(run.WhatIfParametersJson),
            Trough = CashTroughDto.Of(days),
        };
    }
}
