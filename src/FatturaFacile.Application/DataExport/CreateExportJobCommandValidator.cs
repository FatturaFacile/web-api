// <copyright file="CreateExportJobCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DataExport;
using FluentValidation;

namespace FatturaFacile.Application.DataExport;

/// <summary>Checks a request of an export.</summary>
public sealed class CreateExportJobCommandValidator : AbstractValidator<CreateExportJobCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateExportJobCommandValidator"/> class.</summary>
    public CreateExportJobCommandValidator()
    {
        _ = RuleFor(c => c.Dataset).Must(v => v is not null && DataExportDatasets.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("The dataset is not supported.").OverridePropertyName("dataset");
        _ = RuleFor(c => c.From).Must(DataExportDates.IsDayOrEmpty).WithMessage("The date must be yyyy-MM-dd.").OverridePropertyName("from");
        _ = RuleFor(c => c.To).Must(DataExportDates.IsDayOrEmpty).WithMessage("The date must be yyyy-MM-dd.").OverridePropertyName("to");
        _ = RuleFor(c => c).Must(c => DataExportDates.Parse(c.From) is not { } from || DataExportDates.Parse(c.To) is not { } to || to >= from)
            .WithMessage("The end date cannot precede the start date.").OverridePropertyName("to");
        _ = When(c => string.Equals(c.Dataset, DataExportDatasets.AccountantArchive, StringComparison.Ordinal), () =>
        {
            _ = RuleFor(c => c.From).NotEmpty().OverridePropertyName("from");
            _ = RuleFor(c => c.To).NotEmpty().OverridePropertyName("to");
            _ = RuleFor(c => c)
                .Must(c => DataExportDates.Parse(c.From) is not { } from || DataExportDates.Parse(c.To) is not { } to || to < from || DataExportDates.FitsOneYear(from, to))
                .WithMessage("The period cannot be longer than one year.").OverridePropertyName("to");
        });
    }
}
