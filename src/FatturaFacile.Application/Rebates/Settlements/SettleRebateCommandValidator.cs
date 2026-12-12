// <copyright file="SettleRebateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Rebates;
using FluentValidation;

namespace FatturaFacile.Application.Rebates.Settlements;

/// <summary>
/// Validates <see cref="SettleRebateCommand"/>: every field is optional (Laravel "SettleRequest").
/// </summary>
public sealed class SettleRebateCommandValidator : AbstractValidator<SettleRebateCommand>
{
    private const decimal MaxTaxRate = 100m;

    /// <summary>
    /// Initializes a new instance of the <see cref="SettleRebateCommandValidator"/> class.
    /// </summary>
    public SettleRebateCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Amount(failures, "tax_rate", command.TaxRate, Presence.Optional, 0m, MaxTaxRate);
            _ = ContractRules.Filled(failures, "settled_on", command.SettledOn, Presence.Optional);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, RebateSettlement.NotesMaxLength);
        });
    }
}
