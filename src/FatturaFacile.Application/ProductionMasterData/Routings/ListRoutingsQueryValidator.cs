// <copyright file="ListRoutingsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>Validates the list filters.</summary>
public sealed class ListRoutingsQueryValidator : AbstractValidator<ListRoutingsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListRoutingsQueryValidator"/> class.</summary>
    public ListRoutingsQueryValidator()
    {
        this.Check((query, failures) => QueryRules.Uuid(failures, "mfg_item_id", query.MfgItemId));
    }
}
