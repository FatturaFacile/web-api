// <copyright file="CompleteJobCardCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ShopFloor.JobCards;

/// <summary>Validates <see cref="CompleteJobCardCommand"/>.</summary>
public sealed class CompleteJobCardCommandValidator : AbstractValidator<CompleteJobCardCommand>
{
    private const decimal MaxMinutes = 100_000m;

    /// <summary>Initializes a new instance of the <see cref="CompleteJobCardCommandValidator"/> class.</summary>
    public CompleteJobCardCommandValidator()
    {
        this.Check<CompleteJobCardCommand>((command, failures) =>
        {
            ContractRules.Amount(failures, "good_units", command.GoodUnits, Presence.Required, 0m, MasterDataRules.MaxAmount);
            ContractRules.Amount(failures, "scrap_units", command.ScrapUnits, Presence.Optional, 0m, MasterDataRules.MaxAmount);
            ContractRules.Text(failures, "scrap_reason", command.ScrapReason, Presence.Optional, 255);
            ContractRules.Amount(failures, "setup_minutes", command.SetupMinutes, Presence.Optional, 0m, MaxMinutes);
            ContractRules.Amount(failures, "labor_minutes", command.LaborMinutes, Presence.Optional, 0m, MaxMinutes);
        });
    }
}
