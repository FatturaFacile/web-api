// <copyright file="SignatureRecipientRoles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ElectronicSignature;

/// <summary>The roles of a recipient of a signature envelope.</summary>
public static class SignatureRecipientRoles
{
    /// <summary>Signs the document.</summary>
    public const string Signer = "SIGNER";

    /// <summary>Approves the document.</summary>
    public const string Approver = "APPROVER";

    /// <summary>Witnesses the signature.</summary>
    public const string Witness = "WITNESS";

    /// <summary>Only receives a copy.</summary>
    public const string CcRecipient = "CC_RECIPIENT";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Signer, Approver, Witness, CcRecipient];

    /// <summary>Tells whether a role has to act before the envelope is complete.</summary>
    /// <param name="role">The role.</param>
    /// <returns>True for every role but the copy recipient.</returns>
    public static bool Acts(string role) => !string.Equals(role, CcRecipient, StringComparison.Ordinal);
}
