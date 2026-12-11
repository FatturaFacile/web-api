// <copyright file="UpdateRmaCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Returns;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Validates <see cref="UpdateRmaCommand"/> (Laravel "RmaRequest" on PUT: every field is optional, but filled when sent).
/// </summary>
public sealed class UpdateRmaCommandValidator : AbstractValidator<UpdateRmaCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateRmaCommandValidator"/> class.
    /// </summary>
    public UpdateRmaCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            Check(failures, command);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static void Check(List<ValidationFailure> failures, UpdateRmaCommand command)
    {
        ContractRules.Text(failures, "reason_code", command.ReasonCode, Presence.RequiredWhenSent, ReturnReasonCode.CodeMaxLength);
        _ = ContractRules.Filled(failures, "requested_on", command.RequestedOn, Presence.RequiredWhenSent);
        _ = ContractRules.Filled(failures, "override_window", command.OverrideWindow, Presence.Optional);
        ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, Rma.NotesMaxLength);
        RmaLineRules.Lines(failures, command.Lines, Presence.RequiredWhenSent);
    }
}
