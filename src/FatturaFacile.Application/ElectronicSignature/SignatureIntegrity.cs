// <copyright file="SignatureIntegrity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>What the validator found out about the cryptographic integrity of one signature.</summary>
public static class SignatureIntegrity
{
    /// <summary>The signature matches the signed content.</summary>
    public const string Valid = "valid";

    /// <summary>The signature does not match the content or is malformed.</summary>
    public const string Invalid = "invalid";

    /// <summary>The content the signature covers is not in the file (a detached signature), so it cannot be checked.</summary>
    public const string Unverifiable = "unverifiable";
}
