// <copyright file="GenerateSlottingRecommendationsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// Handles <see cref="GenerateSlottingRecommendationsCommand"/> (Laravel "SlottingService::generate"): the pending recommendations of the
/// warehouse are replaced by the moves the analysis of its recent picks proposes.
/// </summary>
/// <param name="recommendations">The slotting recommendations.</param>
/// <param name="analysis">The analysis data reader.</param>
/// <param name="reader">The recommendation presenter.</param>
/// <param name="translator">The translator of the reason.</param>
/// <param name="tenants">The active company.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateSlottingRecommendationsCommandHandler(
    IRepository<SlottingRecommendation> recommendations,
    SlottingAnalysisReader analysis,
    SlottingRecommendationReader reader,
    ITranslator translator,
    ITenantProvider tenants,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GenerateSlottingRecommendationsCommand, SlottingGenerationDto>
{
    /// <inheritdoc/>
    public Task<SlottingGenerationDto> Handle(GenerateSlottingRecommendationsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SlottingGenerationDto> HandleCoreAsync(GenerateSlottingRecommendationsCommand command, CancellationToken cancellationToken)
    {
        var warehouseId = command.WarehouseId.Value!.Value;
        var periodDays = command.PeriodDays.Value ?? GenerateSlottingRecommendationsCommand.DefaultPeriodDays;
        var bins = await analysis.ReadBinsAsync(warehouseId, cancellationToken).ConfigureAwait(false);
        var picks = await analysis.ReadPicksAsync(warehouseId, clock.UtcNow.AddDays(-periodDays), cancellationToken).ConfigureAwait(false);
        var stock = await analysis.ReadStockAsync(warehouseId, cancellationToken).ConfigureAwait(false);
        var rules = await analysis.ReadRulesAsync(warehouseId, cancellationToken).ConfigureAwait(false);
        var plan = SlottingPlanner.Plan(bins, stock, picks, rules, periodDays);

        var stale = await recommendations.ListAsync(r => r.WarehouseId == warehouseId && r.Status == WmsSlottingStatuses.Pending, cancellationToken).ConfigureAwait(false);
        foreach (var recommendation in stale)
        {
            recommendations.Remove(recommendation);
        }

        var created = new List<SlottingRecommendation>(plan.Moves.Count);
        foreach (var move in plan.Moves)
        {
            var reason = await ReasonAsync(move, cancellationToken).ConfigureAwait(false);
            var proposal = new SlottingProposal(move.AbcClass, move.Velocity, periodDays, move.RuleId, move.FromBinId, move.TargetBinType, reason);
            var recommendation = new SlottingRecommendation(warehouseId, move.StockItemId, move.ToBinId, proposal);
            recommendation.AssignTenant(tenants.TenantId);
            await recommendations.AddAsync(recommendation, cancellationToken).ConfigureAwait(false);
            created.Add(recommendation);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var summary = new SlottingSummaryDto(plan.AnalysedItems, created.Count, plan.WithoutFreeBin, periodDays);
        return new SlottingGenerationDto(summary, await reader.PresentAsync(created, cancellationToken).ConfigureAwait(false));
    }

    private async Task<string> ReasonAsync(SlottingMove move, CancellationToken cancellationToken)
    {
        var velocity = move.Velocity.ToString("0.0000", CultureInfo.InvariantCulture);
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["class"] = move.AbcClass,
            ["velocity"] = velocity,
            ["from"] = move.FromBinType,
            ["to"] = move.TargetBinType,
        };
        return await translator.TranslateAsync("wms.slotting.reason", locale: null, parameters, cancellationToken).ConfigureAwait(false)
            ?? $"Class {move.AbcClass} item at {velocity} picks per day sits in a {move.FromBinType} bin: it belongs in a {move.TargetBinType} bin.";
    }
}
