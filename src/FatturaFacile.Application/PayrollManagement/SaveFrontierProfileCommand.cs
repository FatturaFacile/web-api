// <copyright file="SaveFrontierProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Saves the regime, the dates of the status, the municipality of residence in the 20 km zone, the daily return and the Swiss permit of a frontier worker; a field that is not sent is left as it is.</summary>
public sealed record SaveFrontierProfileCommand : ICommand<FrontierProfileDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the year the eligibility check is made for.</summary>
    public Optional<int?> Year { get; init; }

    /// <summary>Gets the stored regime: old, new or not_covered.</summary>
    public Optional<string?> Regime { get; init; }

    /// <summary>Gets the day the frontier status starts.</summary>
    public Optional<DateOnly?> StatusValidFrom { get; init; }

    /// <summary>Gets the day the continuous employment starts.</summary>
    public Optional<DateOnly?> ContinuousEmploymentSince { get; init; }

    /// <summary>Gets a value indicating whether the employment was interrupted.</summary>
    public Optional<bool?> EmploymentInterrupted { get; init; }

    /// <summary>Gets the ISTAT code of the municipality of residence.</summary>
    public Optional<string?> ResidenceMunicipalityIstat { get; init; }

    /// <summary>Gets a value indicating whether the worker returns home every day.</summary>
    public Optional<bool?> ReturnsDaily { get; init; }

    /// <summary>Gets the Swiss canton of work.</summary>
    public Optional<string?> WorkCanton { get; init; }

    /// <summary>Gets the Swiss permit type.</summary>
    public Optional<string?> SwissPermitType { get; init; }

    /// <summary>Gets a value indicating whether the Swiss share was already applied to the tax basis.</summary>
    public Optional<bool?> Apply80PercentBasis { get; init; }
}
