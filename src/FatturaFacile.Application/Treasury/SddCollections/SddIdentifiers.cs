// <copyright file="SddIdentifiers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>The random parts of the SEPA references.</summary>
public static class SddIdentifiers
{
    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    /// <summary>A random upper case alphanumeric text.</summary>
    /// <param name="length">The length.</param>
    /// <returns>The text.</returns>
    public static string Random(int length) => RandomNumberGenerator.GetString(Alphabet, length);
}
