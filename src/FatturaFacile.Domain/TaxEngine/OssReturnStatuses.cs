// <copyright file="OssReturnStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TaxEngine;

/// <summary>Lifecycle of a quarterly OSS / IOSS return.</summary>
public static class OssReturnStatuses
{
    /// <summary>The "draft" value.</summary>
    public const string Draft = "draft";

    /// <summary>The "validated" value.</summary>
    public const string Validated = "validated";

    /// <summary>The "exported" value.</summary>
    public const string Exported = "exported";

    /// <summary>The "submitted" value.</summary>
    public const string Submitted = "submitted";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Validated, Exported, Submitted];
}
