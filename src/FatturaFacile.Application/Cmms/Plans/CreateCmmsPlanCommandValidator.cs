// <copyright file="CreateCmmsPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>Validates <see cref="CreateCmmsPlanCommand"/>.</summary>
public sealed class CreateCmmsPlanCommandValidator : AbstractValidator<CreateCmmsPlanCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateCmmsPlanCommandValidator"/> class.</summary>
    public CreateCmmsPlanCommandValidator()
    {
        this.Check((command, failures) =>
        {
            CmmsPlanRules.Check(failures, command, Presence.Required);
            if (command.AssetId.Value is null)
            {
                ContractRules.Add(failures, "asset_id", "The asset field is required.");
            }
        });
    }
}
