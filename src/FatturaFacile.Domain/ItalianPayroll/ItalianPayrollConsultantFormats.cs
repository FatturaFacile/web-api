// <copyright file="ItalianPayrollConsultantFormats.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ItalianPayroll;

/// <summary>The formats of the payroll consultants the attendance is exported to and the causal codes are mapped for.</summary>
public static class ItalianPayrollConsultantFormats
{
    /// <summary>The Zucchetti format.</summary>
    public const string Zucchetti = "zucchetti";

    /// <summary>The TeamSystem format.</summary>
    public const string TeamSystem = "teamsystem";

    /// <summary>The INAZ format.</summary>
    public const string Inaz = "inaz";

    /// <summary>The GIS format.</summary>
    public const string Gis = "gis";

    /// <summary>The generic CSV format.</summary>
    public const string GenericCsv = "generic_csv";

    /// <summary>Gets every format.</summary>
    public static IReadOnlyList<string> All { get; } = [Zucchetti, TeamSystem, Inaz, Gis, GenericCsv];
}
