// <copyright file="PreviewPickingWaveQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// Handles <see cref="PreviewPickingWaveQuery"/> (Laravel "PickingWaveRuleController::preview"): the criteria are those of the rule,
/// overridden by every filter that was sent with a value.
/// </summary>
/// <param name="rules">The picking wave rules.</param>
/// <param name="builder">The wave simulator.</param>
public sealed class PreviewPickingWaveQueryHandler(IRepository<PickingWaveRule> rules, PickingWavePreviewBuilder builder)
    : IRequestHandler<PreviewPickingWaveQuery, PickingWavePreviewDto>
{
    /// <inheritdoc/>
    public Task<PickingWavePreviewDto> Handle(PreviewPickingWaveQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickingWavePreviewDto> HandleCoreAsync(PreviewPickingWaveQuery query, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(query.RuleId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.PickingWaveRuleNotFound();
        if (!rule.IsActive)
        {
            throw WmsErrors.PickingWaveRuleInactive();
        }

        var strategy = query.Strategy.Value ?? rule.DefaultPickingStrategy;
        return await builder.BuildAsync(PickingWaveCriteriaFactory.Create(rule, query), strategy, query.CartId.Value, cancellationToken).ConfigureAwait(false);
    }
}
