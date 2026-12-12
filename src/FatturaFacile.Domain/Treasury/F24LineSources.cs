// <copyright file="F24LineSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>The accounting records an F24 line can pay.</summary>
public static class F24LineSources
{
    /// <summary>A VAT settlement.</summary>
    public const string VatSettlement = "vat_settlement";

    /// <summary>A withholding tax settlement.</summary>
    public const string WithholdingSettlement = "withholding_settlement";

    /// <summary>A payroll month.</summary>
    public const string PayrollPeriod = "payroll_period";

    /// <summary>Gets every value, in the order of the form.</summary>
    public static IReadOnlyList<string> All { get; } = [VatSettlement, WithholdingSettlement, PayrollPeriod];
}
