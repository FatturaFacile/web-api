// <copyright file="IssueReturnCreditNoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.CreditNotes;

/// <summary>
/// Validates <see cref="IssueReturnCreditNoteCommand"/> (Laravel "IssueReturnCreditNoteRequest").
/// </summary>
public sealed class IssueReturnCreditNoteCommandValidator : AbstractValidator<IssueReturnCreditNoteCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="IssueReturnCreditNoteCommandValidator"/> class.
    /// </summary>
    public IssueReturnCreditNoteCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            _ = ContractRules.Filled(failures, "customer_return_id", command.CustomerReturnId, Presence.Required);
            _ = ContractRules.Filled(failures, "date", command.Date, Presence.Optional);
            _ = ContractRules.Filled(failures, "apply_n2_2", command.ApplyN22, Presence.Optional);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, IssueReturnCreditNoteCommand.NotesMaxLength);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
