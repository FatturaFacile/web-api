// <copyright file="GenerateCrmForecastCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Crm.Leads;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>Handles <see cref="GenerateCrmForecastCommand"/>.</summary>
/// <param name="forecasts">The forecasts.</param>
/// <param name="deals">The deals.</param>
/// <param name="references">The references.</param>
/// <param name="audit">The audit.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateCrmForecastCommandHandler(
    IRepository<CrmSalesForecast> forecasts,
    IRepository<CrmOpportunity> deals,
    CrmReferences references,
    CrmLeadAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GenerateCrmForecastCommand, CrmForecastDto>
{
    /// <inheritdoc/>
    public Task<CrmForecastDto> Handle(GenerateCrmForecastCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Is(string value, string expected) => string.Equals(value, expected, StringComparison.Ordinal);

    private static void Add(CrmSalesForecast forecast, CrmOpportunity deal)
    {
        if (!Is(deal.Status, CrmOpportunityStatuses.Lost) && !Is(deal.Status, CrmOpportunityStatuses.Cancelled))
        {
            forecast.WeightedAmount += deal.ExpectedRevenue;
        }

        if (Is(deal.Status, CrmOpportunityStatuses.Won))
        {
            forecast.ClosedAmount += deal.Amount;
            forecast.CommitAmount += deal.Amount;
            forecast.BestCaseAmount += deal.Amount;
            return;
        }

        if (!Is(deal.Status, CrmOpportunityStatuses.Open))
        {
            return;
        }

        switch (deal.ForecastCategory)
        {
            case CrmForecastCategories.Pipeline:
                forecast.PipelineAmount += deal.Amount;
                forecast.BestCaseAmount += deal.Amount;
                break;
            case CrmForecastCategories.BestCase:
                forecast.BestCaseAmount += deal.Amount;
                break;
            case CrmForecastCategories.Commit:
                forecast.CommitAmount += deal.Amount;
                forecast.BestCaseAmount += deal.Amount;
                break;
        }
    }

    private async Task<CrmForecastDto> HandleCoreAsync(GenerateCrmForecastCommand request, CancellationToken cancellationToken)
    {
        await references.EnsureMemberAsync(request.UserId, "user_id", cancellationToken).ConfigureAwait(false);
        var period = request.Period!;
        var user = request.UserId;
        var found = (await forecasts.ListAsync(f => f.Period == period && f.UserId == user, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var forecast = found ?? new CrmSalesForecast { Period = period, UserId = user };
        if (string.Equals(forecast.Status, "locked", StringComparison.Ordinal))
        {
            throw new ConflictException("crm_forecast_locked", "The forecast is locked.");
        }

        var isMonth = DateOnly.TryParseExact(period + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var start);
        var end = isMonth ? start.AddMonths(1).AddDays(-1) : default;
        var (first, last) = isMonth ? (start, end) : (DateOnly.MinValue, DateOnly.MaxValue);
        var rows = await deals.ListAsync(
            d => (user == null || d.OwnerUserId == user) && d.ExpectedCloseDate >= first && d.ExpectedCloseDate <= last,
            cancellationToken).ConfigureAwait(false);
        forecast.Currency = request.Currency?.ToUpperInvariant() ?? forecast.Currency;
        forecast.QuotaAmount = request.QuotaAmount ?? forecast.QuotaAmount;
        (forecast.PipelineAmount, forecast.BestCaseAmount, forecast.CommitAmount, forecast.ClosedAmount, forecast.WeightedAmount) = (0m, 0m, 0m, 0m, 0m);
        foreach (var deal in rows)
        {
            Add(forecast, deal);
        }

        forecast.AttainmentPercent = forecast.QuotaAmount == 0m ? 0m : Math.Round(forecast.ClosedAmount * 100m / forecast.QuotaAmount, 2, MidpointRounding.ToEven);
        if (found is null)
        {
            await forecasts.AddAsync(forecast, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            forecasts.Update(forecast);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await audit.RecordAsync("CRM_FORECAST_GENERATED", nameof(CrmSalesForecast), forecast.Id, details: null, cancellationToken).ConfigureAwait(false);
        return CrmForecastDto.From(forecast);
    }
}
