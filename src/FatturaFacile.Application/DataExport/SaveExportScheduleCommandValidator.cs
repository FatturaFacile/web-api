// <copyright file="SaveExportScheduleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DataExport;
using FluentValidation;

namespace FatturaFacile.Application.DataExport;

/// <summary>Checks a recurring export. The accountant archive covers the previous month only.</summary>
public sealed class SaveExportScheduleCommandValidator : AbstractValidator<SaveExportScheduleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveExportScheduleCommandValidator"/> class.</summary>
    public SaveExportScheduleCommandValidator()
    {
        _ = RuleFor(c => c.Dataset).Must(v => v is not null && DataExportDatasets.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("The dataset is not supported.").OverridePropertyName("dataset");
        _ = RuleFor(c => c.Frequency).Must(v => v is not null && DataExportFrequencies.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("The frequency is not supported.").OverridePropertyName("frequency");
        _ = RuleFor(c => c)
            .Must(c => c.Period is not null
                && (string.Equals(c.Dataset, DataExportDatasets.AccountantArchive, StringComparison.Ordinal)
                    ? string.Equals(c.Period, DataExportPeriods.PreviousMonth, StringComparison.Ordinal)
                    : DataExportPeriods.All.Contains(c.Period, StringComparer.Ordinal)))
            .WithMessage("The period is not supported.").OverridePropertyName("period");
    }
}
