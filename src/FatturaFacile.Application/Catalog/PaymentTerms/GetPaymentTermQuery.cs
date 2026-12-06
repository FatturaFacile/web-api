// <copyright file="GetPaymentTermQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Catalog.PaymentTerms;

/// <summary>
/// Gets a payment term with its installments ("GET /api/v1/catalog/payment-terms/{id}").
/// </summary>
/// <param name="Id">The payment term identifier.</param>
public sealed record GetPaymentTermQuery(Guid Id) : IQuery<PaymentTermDto>;
