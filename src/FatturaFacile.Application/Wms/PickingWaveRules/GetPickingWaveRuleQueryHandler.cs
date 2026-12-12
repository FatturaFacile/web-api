// <copyright file="GetPickingWaveRuleQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// Handles <see cref="GetPickingWaveRuleQuery"/> (Laravel "PickingWaveRuleController::show").
/// </summary>
/// <param name="rules">The picking wave rules.</param>
/// <param name="reader">The rule presenter.</param>
public sealed class GetPickingWaveRuleQueryHandler(IRepository<PickingWaveRule> rules, PickingWaveRuleReader reader)
    : IRequestHandler<GetPickingWaveRuleQuery, PickingWaveRuleDto>
{
    /// <inheritdoc/>
    public Task<PickingWaveRuleDto> Handle(GetPickingWaveRuleQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickingWaveRuleDto> HandleCoreAsync(GetPickingWaveRuleQuery request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(request.RuleId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.PickingWaveRuleNotFound();
        return (await reader.PresentAsync([rule], cancellationToken).ConfigureAwait(false))[0];
    }
}
