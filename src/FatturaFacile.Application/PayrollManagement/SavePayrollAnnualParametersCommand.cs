// <copyright file="SavePayrollAnnualParametersCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Saves the legal figures of a country and year for the company; a shared row of the same country and year stays as it is.</summary>
public sealed record SavePayrollAnnualParametersCommand : ICommand<PayrollAnnualParameterDto>, ITransactionalRequest
{
    /// <summary>Gets the first year that can be saved.</summary>
    public const int MinimumYear = 2000;

    /// <summary>Gets the last year that can be saved.</summary>
    public const int MaximumYear = 2100;

    /// <summary>Gets the longest legal reference.</summary>
    public const int MaximumReferenceLength = 255;

    /// <summary>Gets the longest name of a figure.</summary>
    public const int MaximumNameLength = 100;

    /// <summary>Gets the country code from the route.</summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>Gets the calendar year from the route.</summary>
    public int Year { get; init; }

    /// <summary>Gets the figures by name.</summary>
    public Optional<IReadOnlyDictionary<string, decimal>?> Parameters { get; init; }

    /// <summary>Gets the law or the circular the figures come from.</summary>
    public Optional<string?> LegalReference { get; init; }
}
