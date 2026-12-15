// <copyright file="DunningReadinessDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Treasury.Collections;

/// <summary>The overdue collections that rose to a higher dunning level.</summary>
/// <param name="EvaluatedCount">How many.</param>
/// <param name="OverdueItems">The collections.</param>
public sealed record DunningReadinessDto(
    [property: JsonPropertyName("evaluated_count")] int EvaluatedCount,
    [property: JsonPropertyName("overdue_items")] IReadOnlyList<ReceivableCollectionDto> OverdueItems);
