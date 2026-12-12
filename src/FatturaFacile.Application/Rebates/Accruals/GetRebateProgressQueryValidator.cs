// <copyright file="GetRebateProgressQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Rebates.Accruals;

/// <summary>
/// Validates <see cref="GetRebateProgressQuery"/>: the date, when sent, is "yyyy-MM-dd".
/// </summary>
public sealed class GetRebateProgressQueryValidator : AbstractValidator<GetRebateProgressQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetRebateProgressQueryValidator"/> class.
    /// </summary>
    public GetRebateProgressQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.AsOf) && !DateOnly.TryParseExact(query.AsOf, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                ContractRules.Add(failures, "as_of", "The as of field must match the format Y-m-d.");
            }
        });
    }
}
