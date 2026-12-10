// <copyright file="GetDashboardDataQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Dashboard.Widgets;
using FluentValidation;

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// Validates <see cref="GetDashboardDataQuery"/>: every named widget must exist.
/// </summary>
public sealed class GetDashboardDataQueryValidator : AbstractValidator<GetDashboardDataQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetDashboardDataQueryValidator"/> class.
    /// </summary>
    /// <param name="registry">The widgets.</param>
    public GetDashboardDataQueryValidator(WidgetRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            foreach (var id in query.RequestedIds().Where(id => !registry.Has(id)))
            {
                context.AddFailure("widgets", $"The dashboard widget \"{id}\" does not exist.");
            }
        });
    }
}
