// <copyright file="ExplodeBomMultiLevelQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Validates <see cref="ExplodeBomMultiLevelQuery"/>.</summary>
public sealed class ExplodeBomMultiLevelQueryValidator : AbstractValidator<ExplodeBomMultiLevelQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExplodeBomMultiLevelQueryValidator"/> class.</summary>
    public ExplodeBomMultiLevelQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.Quantity) && BomAnalysisParameters.Number(query.Quantity) is not (> 0m and <= MasterDataRules.MaxAmount))
            {
                MasterDataRules.Invalid(failures, "quantity");
            }

            BomAnalysisParameters.CheckDate(failures, query.Date);
            if (!string.IsNullOrEmpty(query.MultiLevel) && BomAnalysisParameters.Flag(query.MultiLevel) is null)
            {
                MasterDataRules.Invalid(failures, "multi_level");
            }

            if (!string.IsNullOrEmpty(query.FlattenPhantoms) && BomAnalysisParameters.Flag(query.FlattenPhantoms) is null)
            {
                MasterDataRules.Invalid(failures, "flatten_phantoms");
            }
        });
    }
}
