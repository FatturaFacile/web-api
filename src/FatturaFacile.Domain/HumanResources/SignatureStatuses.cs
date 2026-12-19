// <copyright file="SignatureStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The signature statuses of a job offer.</summary>
public static class SignatureStatuses
{
    /// <summary>No signature was requested.</summary>
    public const string NotRequested = "not_requested";

    /// <summary>The signature is awaited.</summary>
    public const string Pending = "pending";

    /// <summary>The offer is signed.</summary>
    public const string SignedByCandidate = "signed";

    /// <summary>The signature was declined.</summary>
    public const string Declined = "declined";
}
