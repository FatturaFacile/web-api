// <copyright file="SettleRmaCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RmaEngine.Authorizations;

namespace FatturaFacile.Application.RmaEngine.Settlement;

/// <summary>
/// Settles an inspected return financially, line by line, net of the restocking fee ("POST /api/v1/rma-engine/rmas/{id}/settle"): credit note
/// refund (TD04 or Gutschrift), zero-charge replacement, store credit or rejection without refund.
/// </summary>
public sealed record SettleRmaCommand : ICommand<RmaAuthorizationDto>, ITransactionalRequest
{
    /// <summary>The refund by credit note only.</summary>
    public const string RefundCreditNoteOnly = "credit_note_only";

    /// <summary>The refund by credit note and bank transfer.</summary>
    public const string RefundBankTransfer = "bank_transfer";

    /// <summary>Gets the return.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the decisions on the lines.</summary>
    public Optional<IReadOnlyList<RmaSettlementLineInput>?> Resolutions { get; init; }

    /// <summary>Gets whether the credit note is issued now (the default) or left pending.</summary>
    public Optional<bool?> IssueCreditNoteNow { get; init; }

    /// <summary>Gets how the customer is paid back.</summary>
    public Optional<string?> RefundMethod { get; init; }

    /// <summary>Gets the IBAN of the bank refund (the one of the customer when missing).</summary>
    public Optional<string?> RefundIban { get; init; }
}
