// <copyright file="SlottingRuleTarget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// Where a slotting rule sends items.
/// </summary>
/// <param name="BinType">The bin type.</param>
/// <param name="ZoneId">The zone.</param>
/// <param name="Priority">The priority of the rule.</param>
public sealed record SlottingRuleTarget(string BinType, Guid? ZoneId, int Priority);
