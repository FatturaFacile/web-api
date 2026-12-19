// <copyright file="SignatureValidationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The verdicts of the validator.</summary>
public static class SignatureValidationStatuses
{
    /// <summary>Every signature is intact, issued by a trust anchor and made with a certificate that was valid.</summary>
    public const string Valid = "valid";

    /// <summary>Every signature is intact, but at least one is not anchored in the trusted lists, was made with an expired certificate or cannot be checked.</summary>
    public const string Indeterminate = "indeterminate";

    /// <summary>At least one signature does not match the content.</summary>
    public const string Invalid = "invalid";

    /// <summary>The file is readable and holds no signature.</summary>
    public const string NoSignature = "no_signature";

    /// <summary>The file is not a signed document of the format its extension states.</summary>
    public const string Unreadable = "unreadable";
}
