// <copyright file="DeletePaymentTermCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Catalog.PaymentTerms;

/// <summary>
/// Deletes a payment term and its installments ("DELETE /api/v1/catalog/payment-terms/{id}").
/// </summary>
/// <param name="Id">The payment term identifier.</param>
public sealed record DeletePaymentTermCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
