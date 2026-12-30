// <copyright file="GetRecipientDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Gets the recipients dashboard.</summary>
/// <param name="Regime">The regime filter.</param>
/// <param name="Jurisdiction">The jurisdiction filter.</param>
/// <param name="CuCausal">The CU causal filter.</param>
/// <param name="Search">The text searched in name and tax code.</param>
/// <param name="Year">The year; the current one when not set.</param>
/// <param name="OnlyAlerts">"1" or "true" to keep the recipients with alerts only.</param>
public sealed record GetRecipientDashboardQuery(
    string? Regime,
    string? Jurisdiction,
    string? CuCausal,
    string? Search,
    int? Year,
    string? OnlyAlerts) : IRequest<RecipientDashboardDto>;
