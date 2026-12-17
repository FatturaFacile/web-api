// <copyright file="GetCmmsReliabilityQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Cmms;
using FluentValidation;

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>Validates <see cref="GetCmmsReliabilityQuery"/>.</summary>
public sealed class GetCmmsReliabilityQueryValidator : AbstractValidator<GetCmmsReliabilityQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetCmmsReliabilityQueryValidator"/> class.</summary>
    public GetCmmsReliabilityQueryValidator()
    {
        this.Check((query, failures) =>
        {
            CmmsReportRules.Check(failures, query.Scope);
            if (query.AssetLevel is { } level && !CmmsVocabulary.Levels.Contains(level, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "asset_level", "The selected asset level is invalid.");
            }
        });
    }
}
