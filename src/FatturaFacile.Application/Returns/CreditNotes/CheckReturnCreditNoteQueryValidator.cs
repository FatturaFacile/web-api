// <copyright file="CheckReturnCreditNoteQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.CreditNotes;

/// <summary>
/// Validates <see cref="CheckReturnCreditNoteQuery"/> (Laravel "CreditNoteFiscalCheckRequest").
/// </summary>
public sealed class CheckReturnCreditNoteQueryValidator : AbstractValidator<CheckReturnCreditNoteQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CheckReturnCreditNoteQueryValidator"/> class.
    /// </summary>
    public CheckReturnCreditNoteQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            var failures = new List<ValidationFailure>();
            _ = ContractRules.Filled(failures, "customer_return_id", query.CustomerReturnId, Presence.Required);
            _ = ContractRules.Filled(failures, "credit_note_date", query.CreditNoteDate, Presence.Optional);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
