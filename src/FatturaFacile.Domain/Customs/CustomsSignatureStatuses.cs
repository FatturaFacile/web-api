// <copyright file="CustomsSignatureStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Customs;

/// <summary>The outcomes of the signature check of an assessment decision.</summary>
public static class CustomsSignatureStatuses
{
    /// <summary>Signature, digests and certificate chain match.</summary>
    public const string Verified = "verified";

    /// <summary>The signature, a digest or the chain does not match.</summary>
    public const string Invalid = "invalid";

    /// <summary>There was no signed message to check.</summary>
    public const string NotSigned = "not_signed";

    /// <summary>A signature is there but it cannot be checked here.</summary>
    public const string Unsupported = "unsupported";
}
