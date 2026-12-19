// <copyright file="SignatureTokens.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The secrets of the signing links: only the SHA-256 of a token is looked up, the token itself is protected.</summary>
public static class SignatureTokens
{
    private const string Alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const int Length = 48;

    /// <summary>Creates an unguessable token of 48 letters and digits.</summary>
    /// <returns>The token.</returns>
    public static string New()
    {
        var characters = new char[Length];
        for (var index = 0; index < Length; index++)
        {
            characters[index] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
        }

        return new string(characters);
    }

    /// <summary>Computes the SHA-256 of a token.</summary>
    /// <param name="token">The token.</param>
    /// <returns>The lowercase hexadecimal hash.</returns>
    public static string Hash(string token)
    {
        ArgumentNullException.ThrowIfNull(token);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }

    /// <summary>Creates a one-time code of the configured number of digits.</summary>
    /// <returns>The code, with leading zeros.</returns>
    public static string NewCode()
    {
        var limit = (int)Math.Pow(10, SignatureDefaults.OtpDigits);
        return RandomNumberGenerator.GetInt32(limit).ToString(System.Globalization.CultureInfo.InvariantCulture).PadLeft(SignatureDefaults.OtpDigits, '0');
    }
}
