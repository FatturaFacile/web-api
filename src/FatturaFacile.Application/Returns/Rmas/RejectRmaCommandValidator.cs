// <copyright file="RejectRmaCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Validates <see cref="RejectRmaCommand"/> (Laravel "ReasonRequest").
/// </summary>
public sealed class RejectRmaCommandValidator : AbstractValidator<RejectRmaCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RejectRmaCommandValidator"/> class.
    /// </summary>
    public RejectRmaCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            ContractRules.Text(failures, "reason", command.Reason, Presence.Required, RejectRmaCommand.ReasonMaxLength);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
