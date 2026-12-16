// <copyright file="SettleContractCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.Settlement;

/// <summary>Validates <see cref="SettleContractCommand"/>.</summary>
public sealed class SettleContractCommandValidator : AbstractValidator<SettleContractCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SettleContractCommandValidator"/> class.</summary>
    public SettleContractCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "settlement_date", command.SettlementDate, Presence.Required);
            ContractRules.Amount(failures, "amount", command.Amount, Presence.Optional, min: 0m, max: null, minExclusive: true);
            ContractRules.Amount(failures, "spot_rate", command.SpotRate, Presence.Optional, min: 0m, max: null, minExclusive: true);
        });
    }
}
