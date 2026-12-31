// <copyright file="RefreshTerminalPaymentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>A terminal payment, brought up to date with the terminal when it is still open.</summary>
/// <param name="Id">The payment.</param>
public sealed record RefreshTerminalPaymentCommand(Guid Id) : IRequest<PaymentTerminalTransactionDto>;
