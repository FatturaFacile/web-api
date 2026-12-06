// <copyright file="PersonalDataRetentionCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The wire codes of <see cref="PersonalDataRetention"/>.
/// </summary>
public static class PersonalDataRetentionCodes
{
    /// <summary>
    /// Gets the code of a retention class ("erasable", "fiscal_record", "statutory_employment", "evidence").
    /// </summary>
    /// <param name="retention">The class.</param>
    /// <returns>The code.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The class is not known.</exception>
    public static string ToCode(PersonalDataRetention retention) => retention switch
    {
        PersonalDataRetention.Erasable => "erasable",
        PersonalDataRetention.FiscalRecord => "fiscal_record",
        PersonalDataRetention.StatutoryEmployment => "statutory_employment",
        PersonalDataRetention.Evidence => "evidence",
        _ => throw new ArgumentOutOfRangeException(nameof(retention), retention, "Unknown retention class."),
    };
}
