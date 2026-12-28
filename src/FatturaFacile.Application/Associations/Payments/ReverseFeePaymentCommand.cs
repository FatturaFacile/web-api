// <copyright file="ReverseFeePaymentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Payments;

/// <summary>Reverses a recorded payment: the receipt is cancelled and the instalment is due again.</summary>
/// <param name="Id">The payment.</param>
/// <param name="Reason">The reason.</param>
/// <param name="ReversedOn">The accounting date of the reversal; used once payments reach the ledger.</param>
public sealed record ReverseFeePaymentCommand(
    Guid Id,
    string? Reason,
    DateOnly? ReversedOn) : IRequest<FeePaymentDto>;
