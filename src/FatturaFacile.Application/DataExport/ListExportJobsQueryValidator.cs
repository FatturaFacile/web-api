// <copyright file="ListExportJobsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DataExport;
using FluentValidation;

namespace FatturaFacile.Application.DataExport;

/// <summary>Checks the filters of the history.</summary>
public sealed class ListExportJobsQueryValidator : AbstractValidator<ListExportJobsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListExportJobsQueryValidator"/> class.</summary>
    public ListExportJobsQueryValidator()
    {
        _ = RuleFor(q => q.Status).Must(v => v is null || DataExportStatuses.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("The status is not supported.").OverridePropertyName("status");
        _ = RuleFor(q => q.Dataset).Must(v => v is null || DataExportDatasets.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("The dataset is not supported.").OverridePropertyName("dataset");
    }
}
