// <copyright file="GovDashboardActionsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Governance;

/// <summary>The remediation figures.</summary>
/// <param name="Open">The actions to carry out.</param>
/// <param name="Overdue">Those past the due date.</param>
/// <param name="DueNextThirtyDays">Those due within 30 days.</param>
/// <param name="AwaitingVerification">The completed actions not yet verified.</param>
public sealed record GovDashboardActionsDto(
    int Open,
    int Overdue,
    [property: JsonPropertyName("due_next_30_days")] int DueNextThirtyDays,
    int AwaitingVerification);
