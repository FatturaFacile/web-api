// <copyright file="CustomsMasterDataTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Customs;

/// <summary>The customs code tables, as named in the URLs.</summary>
public static class CustomsMasterDataTypes
{
    /// <summary>Tariff numbers.</summary>
    public const string TariffNumbers = "tariff-numbers";

    /// <summary>Statistical keys of a tariff number.</summary>
    public const string StatisticalKeys = "statistical-keys";

    /// <summary>Packaging types.</summary>
    public const string PackagingTypes = "packaging-types";

    /// <summary>Countries.</summary>
    public const string Countries = "countries";

    /// <summary>Types of produced documents.</summary>
    public const string DocumentTypes = "document-types";

    /// <summary>Gets every table.</summary>
    public static IReadOnlyList<string> All { get; } = [TariffNumbers, StatisticalKeys, PackagingTypes, Countries, DocumentTypes];
}
