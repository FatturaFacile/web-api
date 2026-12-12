// <copyright file="GetSlottingRuleQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.SlottingRules;

/// <summary>
/// Reads a slotting rule ("GET /api/v1/wms/slotting-rules/{id}").
/// </summary>
/// <param name="SlottingRuleId">The rule.</param>
public sealed record GetSlottingRuleQuery(Guid SlottingRuleId) : IQuery<SlottingRuleDto>;
