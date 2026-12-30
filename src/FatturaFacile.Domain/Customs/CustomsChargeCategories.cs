// <copyright file="CustomsChargeCategories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Customs;

/// <summary>What a charge of a dossier is for.</summary>
public static class CustomsChargeCategories
{
    /// <summary>Freight.</summary>
    public const string Freight = "freight";

    /// <summary>Handling.</summary>
    public const string Handling = "handling";

    /// <summary>Customs duty.</summary>
    public const string Duty = "duty";

    /// <summary>Import VAT.</summary>
    public const string ImportVat = "import_vat";

    /// <summary>Insurance.</summary>
    public const string Insurance = "insurance";

    /// <summary>Anything else.</summary>
    public const string Other = "other";

    /// <summary>Gets every category.</summary>
    public static IReadOnlyList<string> All { get; } = [Freight, Handling, Duty, ImportVat, Insurance, Other];
}
