// <copyright file="RunInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The period and scope of a run.</summary>
/// <param name="PeriodStart">The first day.</param>
/// <param name="PeriodEnd">The last day.</param>
/// <param name="PeriodKind">The period kind.</param>
/// <param name="AgreementIds">The agreements.</param>
/// <param name="ExchangeRate">The rate that converts the costs to the run currency.</param>
/// <param name="Currency">The currency; that of the first agreement when absent.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Overrides">The manual reclassifications.</param>
public sealed record RunInput(
    DateOnly? PeriodStart,
    DateOnly? PeriodEnd,
    string? PeriodKind,
    IReadOnlyList<Guid?>? AgreementIds,
    decimal? ExchangeRate,
    string? Currency,
    string? Notes,
    IReadOnlyList<RunOverrideInput>? Overrides);
