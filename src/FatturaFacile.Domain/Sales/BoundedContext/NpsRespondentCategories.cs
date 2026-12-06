// <copyright file="NpsRespondentCategories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// The accepted codes of the Laravel enum behind "NpsRespondentCategories".
/// </summary>
public static class NpsRespondentCategories
{
    /// <summary>
    /// The code "promoter".
    /// </summary>
    public const string Promoter = "promoter";

    /// <summary>
    /// The code "passive".
    /// </summary>
    public const string Passive = "passive";

    /// <summary>
    /// The code "detractor".
    /// </summary>
    public const string Detractor = "detractor";

    /// <summary>
    /// Gets every accepted code.
    /// </summary>
    public static IReadOnlyList<string> Values { get; } = [Promoter, Passive, Detractor];
}
