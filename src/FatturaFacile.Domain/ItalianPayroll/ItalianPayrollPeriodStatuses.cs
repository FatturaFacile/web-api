// <copyright file="ItalianPayrollPeriodStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ItalianPayroll;

/// <summary>The states of an Italian payroll period.</summary>
public static class ItalianPayrollPeriodStatuses
{
    /// <summary>The attendance of the month is still open.</summary>
    public const string AttendanceOpen = "attendance_open";

    /// <summary>The attendance was validated.</summary>
    public const string Validated = "validated";

    /// <summary>The attendance was exported to the consultant.</summary>
    public const string ExportedToCdl = "exported_to_cdl";

    /// <summary>The payslips of the consultant were imported.</summary>
    public const string CedoliniImported = "cedolini_imported";

    /// <summary>The salaries were paid.</summary>
    public const string Paid = "paid";
}
