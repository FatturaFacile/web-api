// <copyright file="OverviewResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Application.LiquidityPlanning.Forecast;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.LiquidityPlanning.Overview;

/// <summary>Resolves the scenario of an overview request: the saved scenario overridden by the ad-hoc levers (Laravel "OverviewRequest::levers").</summary>
/// <param name="scenarios">The saved scenarios.</param>
public sealed class OverviewResolver(IRepository<WhatIfScenario> scenarios)
{
    /// <summary>Resolves the levers and the saved scenario of a request.</summary>
    /// <param name="fields">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The levers (null for the baseline only) and the saved scenario, if any.</returns>
    public Task<(Levers? Levers, ScenarioInfoDto? Info)> ResolveAsync(OverviewFields fields, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(fields);
        return ResolveCoreAsync(fields, cancellationToken);
    }

    private static LeversInput Merge(Levers? stored, LeversInput? adHoc)
    {
        var start = stored ?? new Levers();
        var given = adHoc ?? new LeversInput();
        return new LeversInput
        {
            CollectionDelayDays = Pick(given.CollectionDelayDays, stored is null ? null : start.CollectionDelayDays),
            CollectionDelaySharePercent = Pick(given.CollectionDelaySharePercent, stored is null ? null : start.CollectionDelaySharePercent),
            InflowChangePercent = Pick(given.InflowChangePercent, stored is null ? null : start.InflowChangePercent),
            OutflowChangePercent = Pick(given.OutflowChangePercent, stored is null ? null : start.OutflowChangePercent),
            RawMaterialIncreasePercent = Pick(given.RawMaterialIncreasePercent, stored is null ? null : start.RawMaterialIncreasePercent),
            CapexAccelerationDays = Pick(given.CapexAccelerationDays, stored is null ? null : start.CapexAccelerationDays),
            CapexChangePercent = Pick(given.CapexChangePercent, stored is null ? null : start.CapexChangePercent),
            AdditionalFinancingAmount = Pick(given.AdditionalFinancingAmount, stored is null ? null : start.AdditionalFinancingAmount),
            AdditionalFinancingDate = Pick(given.AdditionalFinancingDate, stored?.AdditionalFinancingDate),
        };
    }

    private static Optional<T?> Pick<T>(Optional<T?> given, T? stored)
        where T : struct =>
        given.HasValue && given.Value is not null ? given : new Optional<T?>(stored);

    private async Task<(Levers? Levers, ScenarioInfoDto? Info)> ResolveCoreAsync(OverviewFields fields, CancellationToken cancellationToken)
    {
        var saved = fields.ScenarioId.Value is { } id ? await scenarios.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var adHoc = fields.Levers.Value;
        if (saved is null && adHoc is not { IsEmpty: false })
        {
            return (null, null);
        }

        var stored = saved is null ? null : Levers.FromJson(saved.LeversJson);
        var levers = Levers.From(Merge(stored, adHoc));
        return (levers, saved is null ? null : new ScenarioInfoDto { Id = saved.Id.ToString("D"), Name = saved.Name });
    }
}
