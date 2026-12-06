// <copyright file="StoreOpportunityForecastBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.Opportunities;

/// <summary>
/// Builds an opportunity forecast (Laravel "UpdateOpportunityForecastHandler"): the win probability follows the kanban stage when
/// it is not sent, the amount is weighted by it, and the forecast category and the quota attainment are derived.
/// </summary>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class StoreOpportunityForecastBuilder(ITenantCalendar calendar)
    : ISbcRecordBuilder<StoreOpportunityForecastCommand, SbcOpportunityForecast>
{
    private const string ClosedWon = "closed_won";
    private const string ClosedLost = "closed_lost";
    private const decimal CommitProbability = 70m;
    private const decimal BestCaseProbability = 45m;
    private const decimal DefaultQuota = 100_000m;
    private const int CloseInDays = 30;

    /// <summary>
    /// Gets the default win probability of a kanban stage, in percent.
    /// </summary>
    /// <param name="stage">The kanban stage.</param>
    /// <returns>The probability.</returns>
    public static decimal DefaultProbability(string stage) => stage switch
    {
        ClosedWon => 100m,
        "negotiation" => 75m,
        "proposal" => 50m,
        "qualification" => 25m,
        ClosedLost => 0m,
        _ => 15m,
    };

    /// <summary>
    /// Derives the forecast category from the stage and the probability.
    /// </summary>
    /// <param name="stage">The kanban stage.</param>
    /// <param name="probability">The win probability, in percent.</param>
    /// <returns>The forecast category.</returns>
    public static string CategoryOf(string stage, decimal probability) => stage switch
    {
        ClosedWon => ForecastCategories.ClosedWon,
        ClosedLost => ForecastCategories.Omitted,
        _ when probability >= CommitProbability => ForecastCategories.Commit,
        _ when probability >= BestCaseProbability => ForecastCategories.BestCase,
        _ => ForecastCategories.Pipeline,
    };

    /// <inheritdoc/>
    public Task<SbcOpportunityForecast> BuildAsync(StoreOpportunityForecastCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return BuildCoreAsync(command, cancellationToken);
    }

    private async Task<SbcOpportunityForecast> BuildCoreAsync(StoreOpportunityForecastCommand command, CancellationToken cancellationToken)
    {
        var stage = command.KanbanStage.Value!;
        var probability = command.WinProbabilityPct.Value ?? DefaultProbability(stage);
        var gross = SbcMoney.ToCents(SbcMoney.Normalize(command.GrossAmount.Value ?? 0m));
        var weighted = SbcMoney.ToCents(SbcMoney.Weighted(gross, probability));
        var quota = SbcMoney.ToCents(SbcMoney.Normalize(command.SalesQuotaTarget.Value ?? DefaultQuota));
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return new SbcOpportunityForecast
        {
            DossierId = command.DossierId.Value,
            LeadId = command.LeadId.Value,
            OpportunityCode = command.OpportunityCode.Value ?? SbcCodes.Next("OPP-", 6),
            Title = command.Title.Value!,
            KanbanStage = stage,
            WinProbabilityPct = SbcMoney.Round(probability, 2),
            GrossAmount = gross,
            WeightedAmount = weighted,
            Currency = (command.Currency.Value ?? "CHF").ToUpperInvariant(),
            ForecastCategory = command.ForecastCategory.Value ?? CategoryOf(stage, probability),
            SalesQuotaTarget = quota,
            QuotaAttainmentPct = quota > 0m ? SbcMoney.Round(weighted / quota * 100m, 2) : 0m,
            OwnerName = command.OwnerName.Value ?? "Lukas Meier",
            ExpectedCloseDate = command.ExpectedCloseDate.Value ?? today.AddDays(CloseInDays),
        };
    }
}
