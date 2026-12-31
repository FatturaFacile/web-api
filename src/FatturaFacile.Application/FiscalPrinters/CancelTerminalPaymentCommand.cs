// <copyright file="CancelTerminalPaymentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Cancels an open terminal payment.</summary>
/// <param name="Id">The payment.</param>
public sealed record CancelTerminalPaymentCommand(Guid Id) : IRequest<PaymentTerminalTransactionDto>;
