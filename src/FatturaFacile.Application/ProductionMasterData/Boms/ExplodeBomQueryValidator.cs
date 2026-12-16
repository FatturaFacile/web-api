// <copyright file="ExplodeBomQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Validates the explosion parameters.</summary>
public sealed class ExplodeBomQueryValidator : AbstractValidator<ExplodeBomQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExplodeBomQueryValidator"/> class.</summary>
    public ExplodeBomQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.Quantity)
                && !(decimal.TryParse(query.Quantity, NumberStyles.Number, CultureInfo.InvariantCulture, out var quantity)
                    && quantity > 0m
                    && quantity <= MasterDataRules.MaxAmount))
            {
                MasterDataRules.Invalid(failures, "quantity");
            }

            if (!string.IsNullOrEmpty(query.Date) && !DateOnly.TryParseExact(query.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                MasterDataRules.Invalid(failures, "date");
            }
        });
    }
}
