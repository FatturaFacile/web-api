// <copyright file="CreateCmmsAssetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>Validates <see cref="CreateCmmsAssetCommand"/>.</summary>
public sealed class CreateCmmsAssetCommandValidator : AbstractValidator<CreateCmmsAssetCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateCmmsAssetCommandValidator"/> class.</summary>
    public CreateCmmsAssetCommandValidator()
    {
        this.Check((command, failures) => CmmsAssetRules.Check(failures, command, Presence.Required));
    }
}
