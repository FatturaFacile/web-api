// <copyright file="UpdateCmmsPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>Validates <see cref="UpdateCmmsPlanCommand"/>.</summary>
public sealed class UpdateCmmsPlanCommandValidator : AbstractValidator<UpdateCmmsPlanCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateCmmsPlanCommandValidator"/> class.</summary>
    public UpdateCmmsPlanCommandValidator()
    {
        this.Check((command, failures) =>
        {
            CmmsPlanRules.Check(failures, command, Presence.RequiredWhenSent);
            if (command.AssetId.HasValue)
            {
                ContractRules.Add(failures, "asset_id", "The asset of a plan cannot be changed.");
            }
        });
    }
}
