// <copyright file="ReceiveDefectiveCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Returns;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.AdvanceReplacements;

/// <summary>
/// Validates <see cref="ReceiveDefectiveCommand"/> (Laravel "AdvanceReplacementReceiveRequest").
/// </summary>
public sealed class ReceiveDefectiveCommandValidator : AbstractValidator<ReceiveDefectiveCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReceiveDefectiveCommandValidator"/> class.
    /// </summary>
    public ReceiveDefectiveCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, AdvanceReplacement.NotesMaxLength);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
