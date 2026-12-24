// <copyright file="CustomsDeclarationTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Customs;

/// <summary>The kinds of customs declaration.</summary>
public static class CustomsDeclarationTypes
{
    /// <summary>Import.</summary>
    public const string Import = "import";

    /// <summary>Export.</summary>
    public const string Export = "export";

    /// <summary>Transit.</summary>
    public const string Transit = "transit";

    /// <summary>Gets every type.</summary>
    public static IReadOnlyList<string> All { get; } = [Import, Export, Transit];

    /// <summary>The serviceType of the e-dec schema v4.0; transit has none.</summary>
    /// <param name="type">The declaration type.</param>
    /// <returns>1 for import, 2 for export, otherwise <see langword="null"/>.</returns>
    public static int? EdecServiceType(string type) => type switch
    {
        Import => 1,
        Export => 2,
        _ => null,
    };
}
