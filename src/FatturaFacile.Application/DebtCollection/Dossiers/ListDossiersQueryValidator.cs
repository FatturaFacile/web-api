// <copyright file="ListDossiersQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.DebtCollection.Common;
using FluentValidation;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Validates <see cref="ListDossiersQuery"/>.</summary>
public sealed class ListDossiersQueryValidator : AbstractValidator<ListDossiersQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListDossiersQueryValidator"/> class.</summary>
    public ListDossiersQueryValidator()
    {
        this.Check((query, failures) => DebtFilterRules.Uuid(failures, "customer_id", query.CustomerId));
    }
}
