// <copyright file="GetMatrixCellQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TransferPricing;
using FluentValidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Validates <see cref="GetMatrixCellQuery"/>.</summary>
public sealed class GetMatrixCellQueryValidator : AbstractValidator<GetMatrixCellQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetMatrixCellQueryValidator"/> class.</summary>
    public GetMatrixCellQueryValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(GetMatrixCellQuery query, ValidationContext<GetMatrixCellQuery> context)
    {
        if (string.IsNullOrWhiteSpace(query.AccountCode))
        {
            TransferPricingChecks.Missing(context, "account_code");
        }

        if (string.IsNullOrWhiteSpace(query.Column))
        {
            TransferPricingChecks.Missing(context, "column");
        }

        TransferPricingChecks.MaxLength(context, "account_code", query.AccountCode, 20);
        TransferPricingChecks.MaxLength(context, "column", query.Column, 40);
    }
}
