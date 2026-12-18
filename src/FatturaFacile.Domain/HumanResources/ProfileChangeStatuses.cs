// <copyright file="ProfileChangeStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>Statuses of a profile change request.</summary>
public static class ProfileChangeStatuses
{
    /// <summary>Waiting for a review.</summary>
    public const string Pending = "pending";

    /// <summary>Accepted and applied to the record.</summary>
    public const string Approved = "approved";

    /// <summary>Refused.</summary>
    public const string Rejected = "rejected";
}
