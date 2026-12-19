// <copyright file="SaveConstructionParametersCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Saves the annual hours model of a construction agreement from a date; the parameters of the same agreement and date are replaced.</summary>
public sealed record SaveConstructionParametersCommand : ICommand<PayrollConstructionParameterDto>, ITransactionalRequest
{
    /// <summary>Gets the code of the collective agreement.</summary>
    public Optional<string?> AgreementCode { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>Gets the annual hours.</summary>
    public Optional<decimal?> AnnualHours { get; init; }

    /// <summary>Gets the first month of the accounting year.</summary>
    public Optional<int?> AccountingYearStartMonth { get; init; }

    /// <summary>Gets the minimum wages by level and category.</summary>
    public Optional<IReadOnlyDictionary<string, IReadOnlyDictionary<string, WageMinimumInput>>?> MinimumWages { get; init; }

    /// <summary>Gets the source of the figures.</summary>
    public Optional<string?> Source { get; init; }
}
