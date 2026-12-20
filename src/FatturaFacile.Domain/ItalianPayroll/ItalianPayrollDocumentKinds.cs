// <copyright file="ItalianPayrollDocumentKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ItalianPayroll;

/// <summary>The kinds of document handed to the employees.</summary>
public static class ItalianPayrollDocumentKinds
{
    /// <summary>The monthly payslip (cedolino).</summary>
    public const string Cedolino = "cedolino";

    /// <summary>The annual certification of the income and the withholdings (Certificazione Unica).</summary>
    public const string Cu = "cu";

    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = [Cedolino, Cu];
}
