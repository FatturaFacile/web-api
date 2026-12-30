// <copyright file="RecordFeePaymentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Payments;

/// <summary>Records a payment of an instalment at the desk.</summary>
/// <param name="InstalmentId">The instalment.</param>
/// <param name="Amount">The amount.</param>
/// <param name="PaidOn">The payment date.</param>
/// <param name="Method">The method.</param>
/// <param name="Reference">The external reference.</param>
/// <param name="ReceiptKind">The receipt kind, simple or full.</param>
public sealed record RecordFeePaymentCommand(
    Guid InstalmentId,
    decimal? Amount,
    DateOnly? PaidOn,
    string? Method,
    string? Reference,
    string? ReceiptKind) : IRequest<FeePaymentDto>;
