// <copyright file="CreateReasonCodeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Returns;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// Validates <see cref="CreateReasonCodeCommand"/> (Laravel "ReasonCodeRequest" on POST).
/// </summary>
public sealed partial class CreateReasonCodeCommandValidator : AbstractValidator<CreateReasonCodeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateReasonCodeCommandValidator"/> class.
    /// </summary>
    public CreateReasonCodeCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            ContractRules.Text(failures, "code", command.Code, Presence.Required, ReturnReasonCode.CodeMaxLength);
            if (command.Code.Value is { } code && !CodePattern.IsMatch(code))
            {
                ContractRules.Add(failures, "code", "The code field format is invalid.");
            }

            ContractRules.Text(failures, "label", command.Label, Presence.Required, ReturnReasonCode.LabelMaxLength);
            _ = ContractRules.Filled(failures, "is_defect", command.IsDefect, Presence.Optional);
            _ = ContractRules.Filled(failures, "is_active", command.IsActive, Presence.Optional);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    [GeneratedRegex("^[a-z0-9_]+$", RegexOptions.None, matchTimeoutMilliseconds: 250)]
    private static partial Regex CodePattern { get; }
}
