// <copyright file="SettleRmaCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.RmaEngine.Settlement;

/// <summary>
/// Checks the body of a settlement (Laravel "SettleRmaRequest").
/// </summary>
public sealed class SettleRmaCommandValidator : AbstractValidator<SettleRmaCommand>
{
    /// <summary>The maximum length of an IBAN.</summary>
    public const int IbanMaxLength = 34;

    /// <summary>The refund methods.</summary>
    public static readonly IReadOnlyList<string> RefundMethods = [SettleRmaCommand.RefundCreditNoteOnly, SettleRmaCommand.RefundBankTransfer];

    /// <summary>
    /// Initializes a new instance of the <see cref="SettleRmaCommandValidator"/> class.
    /// </summary>
    public SettleRmaCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            RmaSettlementRules.Check(failures, command.Resolutions);
            _ = ContractRules.Filled(failures, "issue_credit_note_now", command.IssueCreditNoteNow, Presence.Optional);
            ContractRules.OneOf(failures, "refund_method", command.RefundMethod, Presence.Optional, RefundMethods);
            ContractRules.Text(failures, "refund_iban", command.RefundIban, Presence.Optional, IbanMaxLength);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
