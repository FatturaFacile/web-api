// <copyright file="RpFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Reads the identifiers of query filters.</summary>
public static class RpFilters
{
    /// <summary>Parses a filter that was already validated.</summary>
    /// <param name="value">The raw value.</param>
    /// <returns>The identifier, or null when the filter is absent.</returns>
    public static Guid? Id(string? value) => Guid.TryParse(value, out var id) ? id : null;

    /// <summary>Records a failure for a filter that is not an identifier.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The raw value.</param>
    public static void Uuid(ICollection<ValidationFailure> failures, string field, string? value)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (!string.IsNullOrEmpty(value) && !Guid.TryParse(value, out _))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a valid UUID.");
        }
    }
}
