// <copyright file="SettlementValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>The rules shared by the preview and the settlement.</summary>
/// <typeparam name="T">The request.</typeparam>
public abstract class SettlementValidator<T> : AbstractValidator<T>
    where T : SettlementFields
{
    /// <summary>Initializes a new instance of the <see cref="SettlementValidator{T}"/> class.</summary>
    protected SettlementValidator()
    {
        this.Check((request, failures) => ContractRules.OneOf(failures, "valuation_method", request.ValuationMethod, Presence.Optional, LedgerContract.ValuationMethods));
    }
}
