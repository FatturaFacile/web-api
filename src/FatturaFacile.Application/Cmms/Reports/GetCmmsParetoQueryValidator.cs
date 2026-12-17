// <copyright file="GetCmmsParetoQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>Validates <see cref="GetCmmsParetoQuery"/>.</summary>
public sealed class GetCmmsParetoQueryValidator : AbstractValidator<GetCmmsParetoQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetCmmsParetoQueryValidator"/> class.</summary>
    public GetCmmsParetoQueryValidator()
    {
        this.Check((query, failures) =>
        {
            CmmsReportRules.Check(failures, query.Scope);
            if (query.By is not (null or "asset" or "cause"))
            {
                ContractRules.Add(failures, "by", "The selected by is invalid.");
            }
        });
    }
}
