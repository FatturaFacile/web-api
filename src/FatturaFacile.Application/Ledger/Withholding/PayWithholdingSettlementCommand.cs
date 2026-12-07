// <copyright file="PayWithholdingSettlementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// Marks a withholding settlement as paid (Laravel "WithholdingSettlementController@pay"); with a bank account the payment entry
/// is posted.
/// </summary>
/// <param name="Id">The settlement identifier.</param>
public sealed record PayWithholdingSettlementCommand(Guid Id) : ICommand<WithholdingSettlementDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the day of the payment.
    /// </summary>
    public DateOnly? PaymentDate { get; init; }

    /// <summary>
    /// Gets the bank account of the ledger the payment leaves.
    /// </summary>
    public Guid? BankAccountId { get; init; }
}
