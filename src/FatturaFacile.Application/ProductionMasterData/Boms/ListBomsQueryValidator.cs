// <copyright file="ListBomsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Validates the filters.</summary>
public sealed class ListBomsQueryValidator : AbstractValidator<ListBomsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListBomsQueryValidator"/> class.</summary>
    public ListBomsQueryValidator()
    {
        this.Check((query, failures) => QueryRules.Uuid(failures, "mfg_item_id", query.MfgItemId));
    }
}
