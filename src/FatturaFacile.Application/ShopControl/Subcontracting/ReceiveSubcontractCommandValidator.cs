// <copyright file="ReceiveSubcontractCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.ShopControl.Subcontracting;

/// <summary>Checks <see cref="ReceiveSubcontractCommand"/>.</summary>
public sealed class ReceiveSubcontractCommandValidator : AbstractValidator<ReceiveSubcontractCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReceiveSubcontractCommandValidator"/> class.</summary>
    public ReceiveSubcontractCommandValidator()
    {
        this.Check(Fields);
    }

    private static void Fields(ReceiveSubcontractCommand command, ICollection<ValidationFailure> failures)
    {
        ContractRules.Amount(failures, "good_quantity", command.GoodQuantity, Presence.Required, 0m, MasterDataRules.MaxAmount);
        ContractRules.Amount(failures, "scrap_quantity", command.ScrapQuantity, Presence.Optional, 0m, MasterDataRules.MaxAmount);
    }
}
