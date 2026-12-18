// <copyright file="SaveTimeBankSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>Validates <see cref="SaveTimeBankSettingsCommand"/>.</summary>
public sealed class SaveTimeBankSettingsCommandValidator : AbstractValidator<SaveTimeBankSettingsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveTimeBankSettingsCommandValidator"/> class.</summary>
    public SaveTimeBankSettingsCommandValidator()
    {
        this.Check<SaveTimeBankSettingsCommand>((command, failures) =>
        {
            TimeBankValidation.Limit(failures, "cap_minutes", command.CapMinutes, 0, TimeBankValidation.MaximumCapMinutes);
            TimeBankValidation.Limit(failures, "expiry_months", command.ExpiryMonths, 1, TimeBankValidation.MaximumExpiryMonths);
        });
    }
}
