// <copyright file="GetRpHeatmapQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Validates <see cref="GetRpHeatmapQuery"/>.</summary>
public sealed class GetRpHeatmapQueryValidator : AbstractValidator<GetRpHeatmapQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetRpHeatmapQueryValidator"/> class.</summary>
    /// <param name="employees">The employees.</param>
    public GetRpHeatmapQueryValidator(IRepository<Employee> employees)
    {
        this.Check<GetRpHeatmapQuery>((query, failures) => RpWindowRules.Check(failures, query.Window, limitSpan: true));
        this.CheckLookups<GetRpHeatmapQuery>((query, failures, cancellationToken) =>
            RpWindowRules.CheckLookupsAsync(employees, failures, query.Window, cancellationToken));
    }
}
