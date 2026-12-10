// <copyright file="ClmSignatureStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// The states of the e-signature workflow of a CLM contract.
/// </summary>
public static class ClmSignatureStatuses
{
    /// <summary>The value "PendingSignature".</summary>
    public const string PendingSignature = "PendingSignature";

    /// <summary>The value "PrimarySigned".</summary>
    public const string PrimarySigned = "PrimarySigned";

    /// <summary>The value "Completed".</summary>
    public const string Completed = "Completed";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [PendingSignature, PrimarySigned, Completed];
}
