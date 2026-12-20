// <copyright file="SigningFormats.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DocumentTrust;

/// <summary>The formats of a signature.</summary>
public static class SigningFormats
{
    /// <summary>The sealed hash of the platform.</summary>
    public const string LocalSeal = "local-seal";

    /// <summary>A plain detached CMS signature in base 64, made with the certificate of the company.</summary>
    public const string CmsDetached = "cms-detached";
}
