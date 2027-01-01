// <copyright file="CrmSecretFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Creates and hashes the credentials of the public lead addresses.</summary>
public static class CrmSecretFactory
{
    private const string Alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    /// <summary>Creates a signing secret.</summary>
    /// <returns>48 random characters.</returns>
    public static string Secret() => RandomNumberGenerator.GetString(Alphabet, 48);

    /// <summary>Creates a browser API key.</summary>
    /// <returns>"ffl_" followed by 40 random characters.</returns>
    public static string ApiKey() => "ffl_" + RandomNumberGenerator.GetString(Alphabet, 40);

    /// <summary>Hashes a key for storage.</summary>
    /// <param name="value">The key.</param>
    /// <returns>The lower case SHA-256.</returns>
    public static string Hash(string value) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}
