// <copyright file="OssRegimeTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TaxEngine;

/// <summary>Special schemes of an EU return.</summary>
public static class OssRegimeTypes
{
    /// <summary>The "OSS_UNION" value.</summary>
    public const string OssUnion = "OSS_UNION";

    /// <summary>The "IOSS" value.</summary>
    public const string Ioss = "IOSS";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [OssUnion, Ioss];
}
