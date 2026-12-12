// <copyright file="CreateRibaBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Prepares a draft Ri.Ba. batch, a payment batch with method "riba", from open customer invoices. It then follows the submit-approval
/// and approve routes of the payment batches.
/// </summary>
public sealed record CreateRibaBatchCommand : ICommand<RibaPresentationDto>, ITransactionalRequest
{
    /// <summary>Gets the bank account the receipts are credited to (it needs an Italian IBAN).</summary>
    public Optional<Guid?> BankAccountId { get; init; }

    /// <summary>Gets the SIA code of the creditor: five letters or digits.</summary>
    public Optional<string?> SiaCode { get; init; }

    /// <summary>Gets the reference of the batch, generated when left out.</summary>
    public Optional<string?> BatchReference { get; init; }

    /// <summary>Gets the receipts, at least one.</summary>
    public Optional<IReadOnlyList<RibaReceiptInput>?> Receipts { get; init; }
}
