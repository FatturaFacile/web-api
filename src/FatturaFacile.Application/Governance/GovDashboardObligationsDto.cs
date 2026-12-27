// <copyright file="GovDashboardObligationsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Governance;

/// <summary>The obligation figures.</summary>
/// <param name="Open">The open obligations.</param>
/// <param name="Overdue">Those past the due date.</param>
/// <param name="DueNextThirtyDays">Those due within 30 days.</param>
public sealed record GovDashboardObligationsDto(
    int Open,
    int Overdue,
    [property: JsonPropertyName("due_next_30_days")] int DueNextThirtyDays);
