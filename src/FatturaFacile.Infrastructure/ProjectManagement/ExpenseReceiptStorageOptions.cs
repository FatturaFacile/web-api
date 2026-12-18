// <copyright file="ExpenseReceiptStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.ProjectManagement;

/// <summary>Where the receipts of project expense lines are kept.</summary>
public sealed class ExpenseReceiptStorageOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "ProjectExpenseReceiptStorage";

    /// <summary>Gets or sets the directory; empty for "App_Data/project-expense-receipts" next to the application.</summary>
    public string? Directory { get; set; }
}
