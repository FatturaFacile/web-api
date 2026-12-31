// <copyright file="UpdateAccountingSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Validates <see cref="UpdateAccountingSettingsCommand"/>; the accounts are checked by the handler.</summary>
public sealed class UpdateAccountingSettingsCommandValidator : AbstractValidator<UpdateAccountingSettingsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateAccountingSettingsCommandValidator"/> class.</summary>
    public UpdateAccountingSettingsCommandValidator()
    {
        _ = RuleFor(c => c.CompanyId).NotEmpty();
    }
}
