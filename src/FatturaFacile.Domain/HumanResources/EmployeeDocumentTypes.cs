// <copyright file="EmployeeDocumentTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The kinds of document of the personnel file.</summary>
public static class EmployeeDocumentTypes
{
    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = ["contract", "amendment", "id_card", "work_permit", "medical_fitness", "certificate", "training", "nda", "warning", "payslip", "other"];

    /// <summary>Gets the kinds whose history of versions is kept for good.</summary>
    public static IReadOnlyList<string> Versioned { get; } = ["contract", "amendment", "payslip"];

    /// <summary>Gets the kinds with a statutory retention period.</summary>
    public static IReadOnlyList<string> Statutory { get; } = ["contract", "payslip"];
}
