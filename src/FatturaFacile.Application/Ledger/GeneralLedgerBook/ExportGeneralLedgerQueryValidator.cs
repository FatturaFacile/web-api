// <copyright file="ExportGeneralLedgerQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.GeneralLedgerBook;

/// <summary>
/// Validates <see cref="ExportGeneralLedgerQuery"/>: the shared filters and the format "csv" or "json".
/// </summary>
public sealed class ExportGeneralLedgerQueryValidator : GeneralLedgerFilterValidator<ExportGeneralLedgerQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExportGeneralLedgerQueryValidator"/> class.
    /// </summary>
    public ExportGeneralLedgerQueryValidator()
    {
        _ = RuleFor(q => q.Format)
            .Must(format => string.Equals(format, ExportGeneralLedgerQuery.CsvFormat, StringComparison.Ordinal) || string.Equals(format, ExportGeneralLedgerQuery.JsonFormat, StringComparison.Ordinal))
            .When(q => q.Format is not null)
            .WithMessage("The selected format is invalid.")
            .OverridePropertyName("format");
    }
}
