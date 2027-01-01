// <copyright file="CrmPartyLinkOutcomes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The outcomes of linking an account to a contact.</summary>
public static class CrmPartyLinkOutcomes
{
    /// <summary>The "linked" value.</summary>
    public const string Linked = "linked";

    /// <summary>The "created" value.</summary>
    public const string Created = "created";

    /// <summary>The "ambiguous" value.</summary>
    public const string Ambiguous = "ambiguous";

    /// <summary>The "resolved" value.</summary>
    public const string Resolved = "resolved";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Linked, Created, Ambiguous, Resolved];
}
