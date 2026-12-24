// <copyright file="CustomsRegimes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Customs;

/// <summary>The customs systems a declaration is lodged in.</summary>
public static class CustomsRegimes
{
    /// <summary>Swiss e-dec.</summary>
    public const string Edec = "edec";

    /// <summary>Swiss Passar.</summary>
    public const string Passar = "passar";

    /// <summary>Italian AIDA.</summary>
    public const string Aida = "aida";

    /// <summary>Gets every regime.</summary>
    public static IReadOnlyList<string> All { get; } = [Edec, Passar, Aida];
}
