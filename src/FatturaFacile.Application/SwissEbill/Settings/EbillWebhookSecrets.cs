// <copyright file="EbillWebhookSecrets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;

namespace FatturaFacile.Application.SwissEbill.Settings;

/// <summary>
/// Generates webhook secrets.
/// </summary>
public static class EbillWebhookSecrets
{
    /// <summary>
    /// The length of a generated secret.
    /// </summary>
    public const int Length = 48;

    private const string Alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    /// <summary>
    /// Generates a secret.
    /// </summary>
    /// <returns>The secret in clear.</returns>
    public static string Generate() => RandomNumberGenerator.GetString(Alphabet, Length);
}
