// <copyright file="DownloadAccountantArchiveCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DataExport;

/// <summary>Checks the period of an accountant archive.</summary>
public sealed class DownloadAccountantArchiveCommandValidator : AbstractValidator<DownloadAccountantArchiveCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DownloadAccountantArchiveCommandValidator"/> class.</summary>
    public DownloadAccountantArchiveCommandValidator()
    {
        _ = RuleFor(c => c.From).Must(v => DataExportDates.Parse(v) is not null).WithMessage("The date is required as yyyy-MM-dd.").OverridePropertyName("from");
        _ = RuleFor(c => c.To).Must(v => DataExportDates.Parse(v) is not null).WithMessage("The date is required as yyyy-MM-dd.").OverridePropertyName("to");
        _ = RuleFor(c => c)
            .Must(c => DataExportDates.Parse(c.From) is not { } from || DataExportDates.Parse(c.To) is not { } to || to >= from)
            .WithMessage("The end date cannot precede the start date.").OverridePropertyName("to");
        _ = RuleFor(c => c)
            .Must(c => DataExportDates.Parse(c.From) is not { } from || DataExportDates.Parse(c.To) is not { } to || to < from || DataExportDates.FitsOneYear(from, to))
            .WithMessage("The period cannot be longer than one year.").OverridePropertyName("to");
    }
}
