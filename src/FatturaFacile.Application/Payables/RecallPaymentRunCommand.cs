// <copyright file="RecallPaymentRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Takes a payment run back from the CFO, to edit it.
/// </summary>
/// <param name="Id">The run.</param>
public sealed record RecallPaymentRunCommand(Guid Id) : ICommand<PaymentRunDto>, ITransactionalRequest;
