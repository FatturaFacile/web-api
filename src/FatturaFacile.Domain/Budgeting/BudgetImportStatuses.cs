// <copyright file="BudgetImportStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Budgeting;

/// <summary>The outcomes of an import.</summary>
public static class BudgetImportStatuses
{
    /// <summary>The lines were written.</summary>
    public const string Imported = "imported";

    /// <summary>The file has problems and changed nothing.</summary>
    public const string Failed = "failed";

    /// <summary>The file is correct and was only validated.</summary>
    public const string Validated = "validated";
}
