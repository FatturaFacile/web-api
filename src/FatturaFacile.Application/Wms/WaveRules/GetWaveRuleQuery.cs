// <copyright file="GetWaveRuleQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.WaveRules;

/// <summary>
/// Reads a wave rule ("GET /api/v1/wms/wave-rules/{id}").
/// </summary>
/// <param name="WaveRuleId">The rule.</param>
public sealed record GetWaveRuleQuery(Guid WaveRuleId) : IQuery<WaveRuleDto>;
