// <copyright file="DssCategory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The analytical category of a ledger account.</summary>
public enum DssCategory
{
    /// <summary>A balance sheet account without a category.</summary>
    Balance = 0,

    /// <summary>Revenue.</summary>
    Revenue = 1,

    /// <summary>Cost of goods sold.</summary>
    Cogs = 2,

    /// <summary>Operating expense.</summary>
    Opex = 3,

    /// <summary>Depreciation.</summary>
    Depreciation = 4,

    /// <summary>Interest.</summary>
    Interest = 5,

    /// <summary>Income tax.</summary>
    Tax = 6,

    /// <summary>Cash and equivalents.</summary>
    Cash = 7,

    /// <summary>Trade receivables.</summary>
    Receivable = 8,

    /// <summary>Trade payables.</summary>
    Payable = 9,

    /// <summary>Inventory.</summary>
    Inventory = 10,
}
