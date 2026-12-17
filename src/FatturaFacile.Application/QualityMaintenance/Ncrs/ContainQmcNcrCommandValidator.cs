// <copyright file="ContainQmcNcrCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.QualityMaintenance;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>Validates <see cref="ContainQmcNcrCommand"/>.</summary>
public sealed class ContainQmcNcrCommandValidator : AbstractValidator<ContainQmcNcrCommand>
{
    private const decimal MaxAmount = 999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="ContainQmcNcrCommandValidator"/> class.</summary>
    public ContainQmcNcrCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "disposition", command.Disposition, Presence.Required, QmcVocabulary.Dispositions);
            ContractRules.Text(failures, "action", command.Action, Presence.Required, 4000);
            ContractRules.Amount(failures, "quantity_affected", command.QuantityAffected, Presence.Optional, 0m, MaxAmount);
            ContractRules.Amount(failures, "quantity_defective", command.QuantityDefective, Presence.Optional, 0m, MaxAmount);
            ContractRules.Amount(failures, "estimated_cost", command.EstimatedCost, Presence.Optional, 0m, MaxAmount);
        });
    }
}
