// <copyright file="PayslipDocumentTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Mobile;

/// <summary>
/// The kinds of document of the employee drawer (Laravel "PayslipDocument::TYPES").
/// </summary>
public static class PayslipDocumentTypes
{
    /// <summary>A payslip (LUL).</summary>
    public const string Payslip = "payslip";

    /// <summary>The Italian annual certification (Certificazione Unica).</summary>
    public const string Cu = "cu";

    /// <summary>The Swiss salary certificate (Lohnausweis).</summary>
    public const string Lohnausweis = "lohnausweis";

    /// <summary>Gets every type.</summary>
    public static IReadOnlyList<string> All { get; } = [Payslip, Cu, Lohnausweis];
}
