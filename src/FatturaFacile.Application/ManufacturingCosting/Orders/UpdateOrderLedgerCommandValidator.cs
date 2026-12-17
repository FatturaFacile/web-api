// <copyright file="UpdateOrderLedgerCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Validates <see cref="UpdateOrderLedgerCommand"/>.</summary>
public sealed class UpdateOrderLedgerCommandValidator : AbstractValidator<UpdateOrderLedgerCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateOrderLedgerCommandValidator"/> class.</summary>
    public UpdateOrderLedgerCommandValidator()
    {
        this.Check((command, failures) => ContractRules.OneOf(failures, "valuation_method", command.ValuationMethod, Presence.Required, LedgerContract.ValuationMethods));
    }
}
