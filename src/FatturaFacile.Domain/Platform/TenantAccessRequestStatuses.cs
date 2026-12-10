// <copyright file="TenantAccessRequestStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// The lifecycle states of a <see cref="TenantAccessRequest"/>.
/// </summary>
public static class TenantAccessRequestStatuses
{
    /// <summary>
    /// The request waits for a platform administrator.
    /// </summary>
    public const string Pending = "pending";

    /// <summary>
    /// The requester was given access to a company.
    /// </summary>
    public const string Approved = "approved";

    /// <summary>
    /// The request was refused.
    /// </summary>
    public const string Rejected = "rejected";

    /// <summary>
    /// Gets every status.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Pending, Approved, Rejected];
}
