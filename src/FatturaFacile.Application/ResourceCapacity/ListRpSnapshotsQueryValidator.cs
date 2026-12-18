// <copyright file="ListRpSnapshotsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Validates <see cref="ListRpSnapshotsQuery"/>.</summary>
public sealed class ListRpSnapshotsQueryValidator : AbstractValidator<ListRpSnapshotsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListRpSnapshotsQueryValidator"/> class.</summary>
    /// <param name="employees">The employees.</param>
    public ListRpSnapshotsQueryValidator(IRepository<Employee> employees)
    {
        this.Check<ListRpSnapshotsQuery>((query, failures) => RpWindowRules.Check(failures, query.Window, limitSpan: true));
        this.CheckLookups<ListRpSnapshotsQuery>((query, failures, cancellationToken) =>
            RpWindowRules.CheckLookupsAsync(employees, failures, query.Window, cancellationToken));
    }
}
