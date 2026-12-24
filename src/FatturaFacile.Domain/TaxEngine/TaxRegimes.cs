// <copyright file="TaxRegimes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TaxEngine;

/// <summary>Cross-border regimes of a line.</summary>
public static class TaxRegimes
{
    /// <summary>The "none" value.</summary>
    public const string None = "none";

    /// <summary>The "oss_union" value.</summary>
    public const string OssUnion = "oss_union";

    /// <summary>The "ioss" value.</summary>
    public const string Ioss = "ioss";

    /// <summary>The "ch_mail_order" value.</summary>
    public const string ChMailOrder = "ch_mail_order";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [None, OssUnion, Ioss, ChMailOrder];
}
