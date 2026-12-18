// <copyright file="ListRpAllocationsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Validates <see cref="ListRpAllocationsQuery"/>.</summary>
public sealed class ListRpAllocationsQueryValidator : AbstractValidator<ListRpAllocationsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListRpAllocationsQueryValidator"/> class.</summary>
    /// <param name="employees">The employees.</param>
    public ListRpAllocationsQueryValidator(IRepository<Employee> employees)
    {
        this.Check<ListRpAllocationsQuery>((query, failures) => RpWindowRules.Check(failures, query.Window, limitSpan: false));
        this.CheckLookups<ListRpAllocationsQuery>((query, failures, cancellationToken) =>
            RpWindowRules.CheckLookupsAsync(employees, failures, query.Window, cancellationToken));
    }
}
