// <copyright file="GetWhereUsedImpactQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FluentValidation;

namespace FatturaFacile.Application.Plm.WhereUsed;

/// <summary>Validates the date.</summary>
public sealed class GetWhereUsedImpactQueryValidator : AbstractValidator<GetWhereUsedImpactQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetWhereUsedImpactQueryValidator"/> class.</summary>
    public GetWhereUsedImpactQueryValidator()
    {
        this.Check((query, failures) => _ = QueryRules.Date(failures, "date", query.Date));
    }
}
