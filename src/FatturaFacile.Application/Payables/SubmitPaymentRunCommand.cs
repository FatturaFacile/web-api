// <copyright file="SubmitPaymentRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Sends a draft payment run to the CFO.
/// </summary>
/// <param name="Id">The run.</param>
public sealed record SubmitPaymentRunCommand(Guid Id) : ICommand<PaymentRunDto>, ITransactionalRequest;
