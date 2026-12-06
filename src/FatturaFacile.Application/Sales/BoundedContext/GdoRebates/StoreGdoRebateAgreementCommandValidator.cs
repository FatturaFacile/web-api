// <copyright file="StoreGdoRebateAgreementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.BoundedContext.GdoRebates;

/// <summary>
/// Validates <see cref="StoreGdoRebateAgreementCommand"/> with the rules of the Laravel form request.
/// </summary>
public sealed class StoreGdoRebateAgreementCommandValidator : AbstractValidator<StoreGdoRebateAgreementCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StoreGdoRebateAgreementCommandValidator"/> class.
    /// </summary>
    public StoreGdoRebateAgreementCommandValidator()
    {
        this.OptionalText(c => c.AgreementCode.Value, "agreement_code", 40);
        this.RequiredText(c => c.GdoChainName.Value, "gdo_chain_name", 160);
        this.OptionalInteger(c => c.ContractYear.Value, "contract_year", min: 2020, max: 2099);
        this.OptionalExactText(c => c.Currency.Value, "currency", 3);
        this.RequiredNumber(c => c.SellInVolumeAmount.Value, "sell_in_volume_amount", min: 0m, max: null);
        this.OptionalNumber(c => c.SellOutPromoContribution.Value, "sell_out_promo_contribution", min: 0m, max: null);
        this.OptionalInteger(c => c.AccruedMonthsCount.Value, "accrued_months_count", min: 1, max: 12);
    }
}
