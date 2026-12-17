// <copyright file="UpdateAccountingSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.Accounting;

/// <summary>Validates the account codes.</summary>
public sealed class UpdateAccountingSettingsCommandValidator : AbstractValidator<UpdateAccountingSettingsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateAccountingSettingsCommandValidator"/> class.</summary>
    public UpdateAccountingSettingsCommandValidator()
    {
        this.Check((command, failures) =>
        {
            foreach (var (role, code) in command.Codes)
            {
                if (code.Value is { Length: > 0 } value && (value.Length > 50 || !value.All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '-' or '_')))
                {
                    MasterDataRules.Invalid(failures, role + "_account_code");
                }
            }
        });
    }
}
