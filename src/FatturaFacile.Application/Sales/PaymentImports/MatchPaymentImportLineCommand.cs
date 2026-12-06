// <copyright file="MatchPaymentImportLineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.PaymentImports;

/// <summary>
/// Books an unmatched credit of an import on a chosen invoice
/// ("POST /api/v1/sales/payment-imports/{id}/lines/{lineId}/match", Laravel "MatchImportLineRequest").
/// </summary>
/// <param name="ImportId">The import.</param>
/// <param name="LineId">The credit.</param>
public sealed record MatchPaymentImportLineCommand(Guid ImportId, Guid LineId) : ICommand<PaymentImportLineDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the invoice to book the credit on (required, must exist).
    /// </summary>
    public Optional<Guid?> InvoiceId { get; init; }
}
