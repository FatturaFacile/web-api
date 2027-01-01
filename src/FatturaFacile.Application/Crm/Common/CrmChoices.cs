// <copyright file="CrmChoices.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Common;

/// <summary>Checks a value against a closed list.</summary>
public static class CrmChoices
{
    /// <summary>Tells whether a value is absent or one of the choices.</summary>
    /// <param name="value">The value.</param>
    /// <param name="choices">The accepted values, compared exactly.</param>
    /// <returns>Whether the value is accepted.</returns>
    public static bool Allows(string? value, params string[] choices) =>
        value is null || Array.IndexOf(choices, value) >= 0;
}
