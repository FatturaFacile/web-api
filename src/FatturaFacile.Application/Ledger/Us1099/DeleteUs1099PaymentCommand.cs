// <copyright file="DeleteUs1099PaymentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// Deletes a 1099 payment (Laravel "Us1099Controller@destroyPayment").
/// </summary>
/// <param name="Id">The payment identifier.</param>
public sealed record DeleteUs1099PaymentCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
