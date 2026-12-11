// <copyright file="CreateChainCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.DownPayments.Chains;

/// <summary>
/// Validates <see cref="CreateChainCommand"/> (Laravel "CreateChainRequest" and "PlanRules").
/// </summary>
public sealed class CreateChainCommandValidator : AbstractValidator<CreateChainCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateChainCommandValidator"/> class.
    /// </summary>
    public CreateChainCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            ChainPlanRules.Check(failures, command.Plan);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, CreateChainCommand.NotesMaxLength);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
