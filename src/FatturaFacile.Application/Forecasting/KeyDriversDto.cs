// <copyright file="KeyDriversDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>What drives a liquidity projection.</summary>
public sealed record KeyDriversDto
{
    /// <summary>Gets the biggest overdue invoices.</summary>
    public IReadOnlyList<OverdueInvoiceDriverDto> OverdueInvoices { get; init; } = [];

    /// <summary>Gets the biggest statutory outflows.</summary>
    public IReadOnlyList<StatutoryEventDto> StatutoryLiabilities { get; init; } = [];

    /// <summary>Gets the customers whose delay weighs most.</summary>
    public IReadOnlyList<CustomerDelayDriverDto> CustomerDelays { get; init; } = [];
}
