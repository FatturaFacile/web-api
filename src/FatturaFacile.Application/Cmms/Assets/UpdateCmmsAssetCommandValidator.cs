// <copyright file="UpdateCmmsAssetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>Validates <see cref="UpdateCmmsAssetCommand"/>.</summary>
public sealed class UpdateCmmsAssetCommandValidator : AbstractValidator<UpdateCmmsAssetCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateCmmsAssetCommandValidator"/> class.</summary>
    public UpdateCmmsAssetCommandValidator()
    {
        this.Check((command, failures) =>
        {
            CmmsAssetRules.Check(failures, command, Presence.RequiredWhenSent);

            if (command.ParentId.HasValue)
            {
                ContractRules.Add(failures, "parent_id", "The parent id field is prohibited: move the asset instead.");
            }
        });
    }
}
