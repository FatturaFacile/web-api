// <copyright file="IntrastatDeclarationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Intrastat;

/// <summary>The statuses of an INTRASTAT declaration.</summary>
public static class IntrastatDeclarationStatuses
{
    /// <summary>The declaration is being prepared.</summary>
    public const string Draft = "draft";

    /// <summary>The declaration passed the validation.</summary>
    public const string Validated = "validated";

    /// <summary>The declaration was submitted to the customs agency.</summary>
    public const string Submitted = "submitted";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Validated, Submitted];

    /// <summary>Determines whether a declaration of a status can still be changed.</summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> unless the declaration was submitted.</returns>
    public static bool IsEditable(string status) => !string.Equals(status, Submitted, StringComparison.Ordinal);
}
