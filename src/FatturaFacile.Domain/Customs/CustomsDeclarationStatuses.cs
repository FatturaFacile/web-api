// <copyright file="CustomsDeclarationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Customs;

/// <summary>The states of a customs declaration.</summary>
public static class CustomsDeclarationStatuses
{
    /// <summary>Being written.</summary>
    public const string Draft = "draft";

    /// <summary>Checked without errors.</summary>
    public const string Validated = "validated";

    /// <summary>Handed to customs, no answer yet.</summary>
    public const string Submitted = "submitted";

    /// <summary>Accepted by customs.</summary>
    public const string Accepted = "accepted";

    /// <summary>Rejected by customs.</summary>
    public const string Rejected = "rejected";

    /// <summary>Withdrawn before acceptance.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Determines whether the content of a declaration in this status can still change.</summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> for draft, validated and rejected.</returns>
    public static bool IsEditable(string status) =>
        string.Equals(status, Draft, StringComparison.Ordinal)
        || string.Equals(status, Validated, StringComparison.Ordinal)
        || string.Equals(status, Rejected, StringComparison.Ordinal);
}
