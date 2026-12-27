// <copyright file="GovObligationFrameworks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>The frameworks and jurisdictions of the compliance calendar.</summary>
public static class GovObligationFrameworks
{
    /// <summary>Italian organizational model (D.Lgs. 231/2001).</summary>
    public const string Model231 = "d_lgs_231";

    /// <summary>EU General Data Protection Regulation.</summary>
    public const string Gdpr = "gdpr";

    /// <summary>EU NIS2 directive.</summary>
    public const string Nis2 = "nis2";

    /// <summary>Swiss Federal Act on Data Protection.</summary>
    public const string Fadp = "fadp";

    /// <summary>ISO/IEC 27001.</summary>
    public const string Iso27001 = "iso_27001";

    /// <summary>Anything else.</summary>
    public const string Other = "other";

    /// <summary>Gets the frameworks.</summary>
    public static IReadOnlyList<string> All { get; } = [Model231, Gdpr, Nis2, Fadp, Iso27001, Other];

    /// <summary>Gets the jurisdictions.</summary>
    public static IReadOnlyList<string> Jurisdictions { get; } = ["IT", "CH", "EU", "INT"];
}
