// <copyright file="PreviewTimeAndMaterialsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProjectManagement.Timesheets;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Validates <see cref="PreviewTimeAndMaterialsQuery"/>.</summary>
public sealed class PreviewTimeAndMaterialsQueryValidator : AbstractValidator<PreviewTimeAndMaterialsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewTimeAndMaterialsQueryValidator"/> class.</summary>
    public PreviewTimeAndMaterialsQueryValidator()
    {
        this.Check((query, failures) => TimesheetRules.OptionalDate(failures, "up_to_date", query.UpToDate));
    }
}
