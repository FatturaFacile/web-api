// <copyright file="BudgetImportFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Exchange;

/// <summary>The limits and columns of the import file.</summary>
public static class BudgetImportFile
{
    /// <summary>The largest file, 10 MB.</summary>
    public const int MaxBytes = 10 * 1024 * 1024;

    /// <summary>The most data rows.</summary>
    public const int MaxRows = 5000;

    /// <summary>The account code column.</summary>
    public const string AccountCode = "account_code";

    /// <summary>The cost center code column.</summary>
    public const string CostCenterCode = "cost_center_code";

    /// <summary>The project code column.</summary>
    public const string ProjectNumber = "project_number";

    /// <summary>The month or quarter column.</summary>
    public const string Period = "period";

    /// <summary>The amount column.</summary>
    public const string Amount = "amount";

    /// <summary>The quantity column.</summary>
    public const string Quantity = "quantity";

    /// <summary>The unit price column.</summary>
    public const string UnitPrice = "unit_price";

    /// <summary>The notes column.</summary>
    public const string Notes = "notes";

    /// <summary>Gets the columns of the template, in order.</summary>
    public static IReadOnlyList<string> Columns { get; } = [AccountCode, CostCenterCode, ProjectNumber, Period, Amount, Quantity, UnitPrice, Notes];
}
