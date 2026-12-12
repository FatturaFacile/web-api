// <copyright file="GetPickingWaveRuleQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// Reads a picking wave rule ("GET /api/v1/wms/picking/wave-rules/{id}").
/// </summary>
/// <param name="RuleId">The rule.</param>
public sealed record GetPickingWaveRuleQuery(Guid RuleId) : IQuery<PickingWaveRuleDto>;
