// <copyright file="PlanWaveCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Waves;

/// <summary>
/// Plans a wave from a wave rule: the open pick tasks the rule selects join the new wave ("POST /api/v1/wms/waves/plan").
/// </summary>
public sealed record PlanWaveCommand : ICommand<WaveDto>, ITransactionalRequest
{
    /// <summary>Gets the wave rule.</summary>
    public Optional<Guid?> WaveRuleId { get; init; }
}
