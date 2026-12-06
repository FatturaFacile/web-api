// <copyright file="ListPaymentTermsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Catalog.PaymentTerms;

/// <summary>
/// Lists the payment terms of the tenant plus the shared ones, by name, with their installments
/// ("GET /api/v1/catalog/payment-terms").
/// </summary>
public sealed record ListPaymentTermsQuery : IQuery<IReadOnlyList<PaymentTermDto>>;
