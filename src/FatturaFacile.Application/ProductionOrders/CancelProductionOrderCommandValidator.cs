// <copyright file="CancelProductionOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Validates <see cref="CancelProductionOrderCommand"/>.</summary>
public sealed class CancelProductionOrderCommandValidator : AbstractValidator<CancelProductionOrderCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CancelProductionOrderCommandValidator"/> class.</summary>
    public CancelProductionOrderCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "reason", command.Reason, Presence.Required, 1000));
    }
}
