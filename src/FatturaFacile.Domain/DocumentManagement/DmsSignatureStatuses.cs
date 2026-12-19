// <copyright file="DmsSignatureStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DocumentManagement;

/// <summary>The signature states a document can be searched by.</summary>
public static class DmsSignatureStatuses
{
    /// <summary>No signature was asked for.</summary>
    public const string None = "none";

    /// <summary>A signature is awaited.</summary>
    public const string Pending = "pending";

    /// <summary>The document is signed.</summary>
    public const string Complete = "signed";

    /// <summary>A signer declined.</summary>
    public const string Declined = "declined";

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } = [None, Pending, Complete, Declined];
}
