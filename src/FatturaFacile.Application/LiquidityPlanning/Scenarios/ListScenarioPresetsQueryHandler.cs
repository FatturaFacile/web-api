// <copyright file="ListScenarioPresetsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Common;
using MediatR;

namespace FatturaFacile.Application.LiquidityPlanning.Scenarios;

/// <summary>Handles <see cref="ListScenarioPresetsQuery"/>.</summary>
public sealed class ListScenarioPresetsQueryHandler : IRequestHandler<ListScenarioPresetsQuery, IReadOnlyList<ScenarioPresetDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ScenarioPresetDto>> Handle(ListScenarioPresetsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        IReadOnlyList<ScenarioPresetDto> presets =
        [
            .. ScenarioPreset.All.Select(p => new ScenarioPresetDto { Code = p.Code, NameKey = p.NameKey, DescriptionKey = p.DescriptionKey, Levers = p.Levers.ToDto() }),
        ];
        return Task.FromResult(presets);
    }
}
