// <copyright file="ListExclusionsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.DebtCollection.Common;
using FluentValidation;

namespace FatturaFacile.Application.DebtCollection.Exclusions;

/// <summary>Validates <see cref="ListExclusionsQuery"/>.</summary>
public sealed class ListExclusionsQueryValidator : AbstractValidator<ListExclusionsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListExclusionsQueryValidator"/> class.</summary>
    public ListExclusionsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            DebtFilterRules.Uuid(failures, "customer_id", query.Filters.CustomerId);
            DebtFilterRules.Flag(failures, "active", query.Filters.Active);
        });
    }
}
