// <copyright file="SigningDrivers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DocumentTrust;

/// <summary>The drivers that sign documents.</summary>
public static class SigningDrivers
{
    /// <summary>The seal of the platform: the hash of the content is protected with the keys of the platform.</summary>
    public const string Local = "local";

    /// <summary>A detached CMS signature made with the certificate of the company.</summary>
    public const string Cades = "cades";

    /// <summary>Gets every driver.</summary>
    public static IReadOnlyList<string> All { get; } = [Local, Cades];
}
