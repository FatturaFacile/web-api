// <copyright file="AcademyCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;

namespace FatturaFacile.Application.Academy.Common;

/// <summary>
/// Random upper case alphanumeric codes (join codes and certificate codes).
/// </summary>
public static class AcademyCodes
{
    /// <summary>The length of a join code.</summary>
    public const int JoinCodeLength = 8;

    /// <summary>The length of the random part of a certificate code.</summary>
    public const int CertificateRandomLength = 16;

    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    /// <summary>Creates a join code.</summary>
    /// <returns>The code.</returns>
    public static string JoinCode() => RandomNumberGenerator.GetString(Alphabet, JoinCodeLength);

    /// <summary>Creates a certificate code.</summary>
    /// <returns>The code.</returns>
    public static string CertificateCode() => "ACA-" + RandomNumberGenerator.GetString(Alphabet, CertificateRandomLength);
}
