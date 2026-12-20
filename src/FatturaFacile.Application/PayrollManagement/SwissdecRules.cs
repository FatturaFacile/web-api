// <copyright file="SwissdecRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The rules of the requests of the Swissdec routes.</summary>
public static class SwissdecRules
{
    /// <summary>Checks the year and the version.</summary>
    /// <typeparam name="T">The type of the validated request.</typeparam>
    /// <param name="year">The year.</param>
    /// <param name="version">The version of the declaration.</param>
    /// <param name="context">The validation context.</param>
    public static void Check<T>(int? year, string? version, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        PayrollPeriodRules.CheckYear(year, context);
        if (!SalaryDeclarationVersions.IsValid(version))
        {
            context.AddFailure("version", "The selected version is invalid.");
        }
    }
}
