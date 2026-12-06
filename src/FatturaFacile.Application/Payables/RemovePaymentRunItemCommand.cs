// <copyright file="RemovePaymentRunItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Takes an invoice out of a draft payment run ("DELETE .../payment-runs/{id}/items/{itemId}").
/// </summary>
/// <param name="Id">The run.</param>
/// <param name="ItemId">The open item of the invoice.</param>
public sealed record RemovePaymentRunItemCommand(Guid Id, Guid ItemId) : ICommand<PaymentRunDto>, ITransactionalRequest;
