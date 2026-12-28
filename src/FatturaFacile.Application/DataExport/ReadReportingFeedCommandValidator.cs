// <copyright file="ReadReportingFeedCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DataExport;

/// <summary>Checks the period of a feed request.</summary>
public sealed class ReadReportingFeedCommandValidator : AbstractValidator<ReadReportingFeedCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReadReportingFeedCommandValidator"/> class.</summary>
    public ReadReportingFeedCommandValidator()
    {
        _ = RuleFor(c => c.From).Must(DataExportDates.IsDayOrEmpty).WithMessage("The date must be yyyy-MM-dd.").OverridePropertyName("from");
        _ = RuleFor(c => c.To).Must(DataExportDates.IsDayOrEmpty).WithMessage("The date must be yyyy-MM-dd.").OverridePropertyName("to");
    }
}
