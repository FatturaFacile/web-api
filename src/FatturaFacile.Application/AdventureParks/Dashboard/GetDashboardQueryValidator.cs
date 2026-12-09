// <copyright file="GetDashboardQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FluentValidation;

namespace FatturaFacile.Application.AdventureParks.Dashboard;

/// <summary>
/// Validates the requested day.
/// </summary>
public sealed class GetDashboardQueryValidator : AbstractValidator<GetDashboardQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetDashboardQueryValidator"/> class.
    /// </summary>
    public GetDashboardQueryValidator()
    {
        _ = RuleFor(q => q.Date)
            .Must(ParkDay.IsValid)
            .WithMessage("The date field must match the format Y-m-d.")
            .OverridePropertyName("date");
    }
}
