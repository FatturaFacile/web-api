// <copyright file="ListRpResourcesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Validates <see cref="ListRpResourcesQuery"/>.</summary>
public sealed class ListRpResourcesQueryValidator : AbstractValidator<ListRpResourcesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListRpResourcesQueryValidator"/> class.</summary>
    public ListRpResourcesQueryValidator()
    {
        this.Check<ListRpResourcesQuery>((query, failures) => RpFilters.Uuid(failures, "department_id", query.DepartmentId));
    }
}
