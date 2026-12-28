// <copyright file="StatutoryEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>A statutory cash outflow: a tax, a social security instalment or a payroll peak.</summary>
public sealed record StatutoryEventDto
{
    /// <summary>Gets the day the cash leaves the account (yyyy-MM-dd).</summary>
    public string Date { get; init; } = string.Empty;

    /// <summary>Gets the day the law sets, before the roll to the next business day.</summary>
    public string NominalDate { get; init; } = string.Empty;

    /// <summary>Gets the code of the event.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the category: tax, social_security or payroll.</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; init; }
}
