// <copyright file="UpdateReturnsSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Returns;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// Validates <see cref="UpdateReturnsSettingsCommand"/> (Laravel "ReturnsSettingsRequest").
/// </summary>
public sealed class UpdateReturnsSettingsCommandValidator : AbstractValidator<UpdateReturnsSettingsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateReturnsSettingsCommandValidator"/> class.
    /// </summary>
    public UpdateReturnsSettingsCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            ContractRules.WholeNumber(failures, "return_window_days", command.ReturnWindowDays, Presence.Required, 0);
            if (command.ReturnWindowDays.Value > ReturnsSetting.MaxWindowDays)
            {
                ContractRules.Add(failures, "return_window_days", "The return window days field must not be greater than 3650.");
            }

            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
