// <copyright file="GetRpUtilizationQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Validates <see cref="GetRpUtilizationQuery"/>.</summary>
public sealed class GetRpUtilizationQueryValidator : AbstractValidator<GetRpUtilizationQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetRpUtilizationQueryValidator"/> class.</summary>
    /// <param name="employees">The employees.</param>
    public GetRpUtilizationQueryValidator(IRepository<Employee> employees)
    {
        this.Check<GetRpUtilizationQuery>((query, failures) => RpWindowRules.Check(failures, query.Window, limitSpan: true));
        this.CheckLookups<GetRpUtilizationQuery>((query, failures, cancellationToken) =>
            RpWindowRules.CheckLookupsAsync(employees, failures, query.Window, cancellationToken));
    }
}
