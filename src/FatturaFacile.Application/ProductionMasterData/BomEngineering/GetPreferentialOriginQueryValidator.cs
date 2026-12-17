// <copyright file="GetPreferentialOriginQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Validates <see cref="GetPreferentialOriginQuery"/>.</summary>
public sealed class GetPreferentialOriginQueryValidator : AbstractValidator<GetPreferentialOriginQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetPreferentialOriginQueryValidator"/> class.</summary>
    public GetPreferentialOriginQueryValidator()
    {
        this.Check((query, failures) =>
        {
            BomAnalysisParameters.CheckDate(failures, query.Date);
            if (!string.IsNullOrEmpty(query.ThresholdPercentage) && BomAnalysisParameters.Number(query.ThresholdPercentage) is not (>= 0m and <= 100m))
            {
                MasterDataRules.Invalid(failures, "threshold_percentage");
            }
        });
    }
}
