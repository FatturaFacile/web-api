// <copyright file="CheckMarginOverrideQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Pricing.MarginOverrides;

/// <summary>
/// Gets the margin verdict of a stored sales document
/// ("GET /api/v1/pricing/margin-overrides/check/{documentType}/{documentId}").
/// </summary>
/// <param name="DocumentType">The document type: sales_quote or sales_order.</param>
/// <param name="DocumentId">The document.</param>
public sealed record CheckMarginOverrideQuery(string DocumentType, Guid DocumentId) : IQuery<MarginCheckDto>;
