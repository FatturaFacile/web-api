// <copyright file="ExportItalianPayrollAttendanceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Exports the validated attendance of a month to the payroll consultant as a file.</summary>
public sealed record ExportItalianPayrollAttendanceCommand : ICommand<LedgerExportFile>, ITransactionalRequest
{
    /// <summary>Gets the period.</summary>
    public Guid PeriodId { get; init; }

    /// <summary>Gets the format of the consultant.</summary>
    public string? ConsultantFormat { get; init; }

    /// <summary>Gets the code of the company at the consultant.</summary>
    public string? CompanyCode { get; init; }
}
