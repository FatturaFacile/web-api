// <copyright file="ConfirmOperationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Validates <see cref="ConfirmOperationCommand"/>.</summary>
public sealed class ConfirmOperationCommandValidator : AbstractValidator<ConfirmOperationCommand>
{
    private const decimal MaxMinutes = 1_000_000m;

    /// <summary>Initializes a new instance of the <see cref="ConfirmOperationCommandValidator"/> class.</summary>
    public ConfirmOperationCommandValidator()
    {
        this.Check(Fields);
    }

    private static void Fields(ConfirmOperationCommand command, ICollection<ValidationFailure> failures)
    {
        Number(failures, "setup_minutes", command.SetupMinutes, MaxMinutes);
        Number(failures, "run_minutes", command.RunMinutes, MaxMinutes);
        Number(failures, "labor_minutes", command.LaborMinutes, MaxMinutes);
        Number(failures, "downtime_minutes", command.DowntimeMinutes, MaxMinutes);
        Number(failures, "good_quantity", command.GoodQuantity, MasterDataRules.MaxAmount);
        Number(failures, "scrap_quantity", command.ScrapQuantity, MasterDataRules.MaxAmount);
        ContractRules.Text(failures, "scrap_reason", command.ScrapReason, command.ScrapQuantity.Value is > 0m ? Presence.Required : Presence.Optional, 255);
    }

    private static void Number(ICollection<ValidationFailure> failures, string field, Optional<decimal?> value, decimal max) =>
        ContractRules.Amount(failures, field, value, Presence.Optional, 0m, max);
}
