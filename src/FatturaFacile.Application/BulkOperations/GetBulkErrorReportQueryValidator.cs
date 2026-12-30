// <copyright file="GetBulkErrorReportQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Validates <see cref="GetBulkErrorReportQuery"/>.</summary>
public sealed class GetBulkErrorReportQueryValidator : AbstractValidator<GetBulkErrorReportQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetBulkErrorReportQueryValidator"/> class.</summary>
    public GetBulkErrorReportQueryValidator()
    {
        _ = RuleFor(q => q.Format).Must(f => f is null || string.Equals(f, "csv", StringComparison.Ordinal) || string.Equals(f, "xlsx", StringComparison.Ordinal)).WithMessage("The format must be csv or xlsx.").OverridePropertyName("format");
    }
}
