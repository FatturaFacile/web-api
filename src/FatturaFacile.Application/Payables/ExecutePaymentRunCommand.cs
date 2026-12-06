// <copyright file="ExecutePaymentRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Executes an authorized payment run: the payments are recorded and the items closed.
/// </summary>
/// <param name="Id">The run.</param>
public sealed record ExecutePaymentRunCommand(Guid Id) : ICommand<PaymentRunDto>, ITransactionalRequest;
