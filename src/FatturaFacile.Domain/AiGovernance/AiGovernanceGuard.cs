// <copyright file="AiGovernanceGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// Argument checks of the records that an object parameter carries, reporting the member of the parameter that is wrong.
/// </summary>
internal static class AiGovernanceGuard
{
    /// <summary>Requires a text.</summary>
    /// <param name="value">The value.</param>
    /// <param name="member">The member of the parameter that holds the value.</param>
    /// <param name="parameter">The parameter.</param>
    /// <exception cref="ArgumentException">The value is empty.</exception>
    internal static void Required(string? value, string member, string parameter)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"The {member} is required.", parameter);
        }
    }

    /// <summary>Requires a number that is not negative.</summary>
    /// <param name="value">The value.</param>
    /// <param name="member">The member of the parameter that holds the value.</param>
    /// <param name="parameter">The parameter.</param>
    /// <exception cref="ArgumentOutOfRangeException">The value is negative.</exception>
    internal static void NotNegative(long value, string member, string parameter)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(parameter, value, $"The {member} must not be negative.");
        }
    }
}
