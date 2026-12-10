// <copyright file="SupportPasswordGenerator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;

namespace FatturaFacile.Application.SupportBootstrap;

/// <summary>
/// Generates the strong initial password of the support account (Laravel "Str::password(24)").
/// </summary>
public static class SupportPasswordGenerator
{
    /// <summary>The length of the password.</summary>
    public const int Length = 24;

    private const string Lower = "abcdefghijkmnopqrstuvwxyz";
    private const string Upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
    private const string Digits = "23456789";
    private const string Symbols = "!@#$%^&*()-_=+[]{}";

    /// <summary>Generates a password with at least a lower case letter, an upper case letter, a digit and a symbol.</summary>
    /// <returns>The password.</returns>
    public static string Generate()
    {
        const string all = Lower + Upper + Digits + Symbols;
        var chars = new List<char>(Length);
        chars.AddRange(RandomNumberGenerator.GetItems<char>(Lower, 1));
        chars.AddRange(RandomNumberGenerator.GetItems<char>(Upper, 1));
        chars.AddRange(RandomNumberGenerator.GetItems<char>(Digits, 1));
        chars.AddRange(RandomNumberGenerator.GetItems<char>(Symbols, 1));
        chars.AddRange(RandomNumberGenerator.GetItems<char>(all, Length - chars.Count));
        var array = chars.ToArray();
        RandomNumberGenerator.Shuffle(array.AsSpan());
        return new string(array);
    }
}
