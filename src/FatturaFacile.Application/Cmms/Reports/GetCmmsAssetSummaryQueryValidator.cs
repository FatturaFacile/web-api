// <copyright file="GetCmmsAssetSummaryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>Validates <see cref="GetCmmsAssetSummaryQuery"/>.</summary>
public sealed class GetCmmsAssetSummaryQueryValidator : AbstractValidator<GetCmmsAssetSummaryQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetCmmsAssetSummaryQueryValidator"/> class.</summary>
    public GetCmmsAssetSummaryQueryValidator()
    {
        this.Check((query, failures) => CmmsReportRules.Check(failures, query.Scope));
    }
}
