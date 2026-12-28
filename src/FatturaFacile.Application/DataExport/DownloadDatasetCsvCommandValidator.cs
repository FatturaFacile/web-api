// <copyright file="DownloadDatasetCsvCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DataExport;

/// <summary>Checks the period of a CSV download.</summary>
public sealed class DownloadDatasetCsvCommandValidator : AbstractValidator<DownloadDatasetCsvCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DownloadDatasetCsvCommandValidator"/> class.</summary>
    public DownloadDatasetCsvCommandValidator()
    {
        _ = RuleFor(c => c.From).Must(DataExportDates.IsDayOrEmpty).WithMessage("The date must be yyyy-MM-dd.").OverridePropertyName("from");
        _ = RuleFor(c => c.To).Must(DataExportDates.IsDayOrEmpty).WithMessage("The date must be yyyy-MM-dd.").OverridePropertyName("to");
    }
}
