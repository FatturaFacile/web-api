// <copyright file="VatValidationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.MultiCountryTaxEngine;

/// <summary>The VAT validation statuses.</summary>
public static class VatValidationStatuses
{
    /// <summary>The number is accepted.</summary>
    public const string Valid = "VALID";

    /// <summary>The number is refused.</summary>
    public const string Invalid = "INVALID";

    /// <summary>No number was checked.</summary>
    public const string NotApplicable = "NOT_APPLICABLE";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Valid, Invalid, NotApplicable];
}
