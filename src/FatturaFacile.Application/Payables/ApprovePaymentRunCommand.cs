// <copyright file="ApprovePaymentRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The CFO approves a payment run: its items become authorized.
/// </summary>
/// <param name="Id">The run.</param>
public sealed record ApprovePaymentRunCommand(Guid Id) : ICommand<PaymentRunDto>, ITransactionalRequest;
