// <copyright file="F24DelegationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>The statuses of an F24 delegation (Laravel "F24Delegation" constants).</summary>
public static class F24DelegationStatuses
{
    /// <summary>Editable, not yet checked.</summary>
    public const string Draft = "draft";

    /// <summary>Checked without problems.</summary>
    public const string Validated = "validated";

    /// <summary>The telematic file is stored.</summary>
    public const string Generated = "generated";

    /// <summary>Marked as paid.</summary>
    public const string Paid = "paid";

    /// <summary>Sent to the channel.</summary>
    public const string Submitted = "submitted";

    /// <summary>Closed by the quietanza.</summary>
    public const string Settled = "settled";

    /// <summary>Refused by the channel.</summary>
    public const string Rejected = "rejected";

    /// <summary>Gets every value, in the order of the form.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Validated, Generated, Paid, Submitted, Settled, Rejected];
}
