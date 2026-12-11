// <copyright file="UpdateReasonCodeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Returns;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// Validates <see cref="UpdateReasonCodeCommand"/> (Laravel "ReasonCodeRequest" on PUT).
/// </summary>
public sealed class UpdateReasonCodeCommandValidator : AbstractValidator<UpdateReasonCodeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateReasonCodeCommandValidator"/> class.
    /// </summary>
    public UpdateReasonCodeCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            ContractRules.Text(failures, "label", command.Label, Presence.RequiredWhenSent, ReturnReasonCode.LabelMaxLength);
            _ = ContractRules.Filled(failures, "is_defect", command.IsDefect, Presence.Optional);
            _ = ContractRules.Filled(failures, "is_active", command.IsActive, Presence.Optional);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
