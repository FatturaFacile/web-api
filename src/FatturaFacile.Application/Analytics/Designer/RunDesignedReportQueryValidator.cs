// <copyright file="RunDesignedReportQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Semantic;
using FluentValidation;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>Bounds the paging.</summary>
public sealed class RunDesignedReportQueryValidator : AbstractValidator<RunDesignedReportQuery>
{
    /// <summary>Initializes a new instance of the <see cref="RunDesignedReportQueryValidator"/> class.</summary>
    public RunDesignedReportQueryValidator()
    {
        _ = RuleFor(q => q.Page).InclusiveBetween(1, ReportPaging.MaxPage).OverridePropertyName("page");
        _ = RuleFor(q => q.PerPage).InclusiveBetween(1, ReportEngine.MaxPerPage).OverridePropertyName("per_page");
    }
}
