// <copyright file="GetItemImplosionQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>Validates the date.</summary>
public sealed class GetItemImplosionQueryValidator : AbstractValidator<GetItemImplosionQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetItemImplosionQueryValidator"/> class.</summary>
    public GetItemImplosionQueryValidator()
    {
        this.Check((query, failures) => _ = QueryRules.Date(failures, "date", query.Date));
    }
}
