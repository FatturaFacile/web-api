// <copyright file="ListManualItemsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LiquidityPlanning.ManualItems;

/// <summary>Lists the manual forecast items by first date and label.</summary>
public sealed record ListManualItemsQuery : IQuery<IReadOnlyList<ManualItemDto>>;
