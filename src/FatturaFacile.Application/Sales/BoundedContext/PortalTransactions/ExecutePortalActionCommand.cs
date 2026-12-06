// <copyright file="ExecutePortalActionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.PortalTransactions;

/// <summary>
/// Executes a self-service portal action ("POST /api/v1/sales-bounded-context/portal-transactions").
/// </summary>
public sealed record ExecutePortalActionCommand : ICommand<SbcPortalTransactionDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Optional<Guid?> DossierId { get; init; }

    /// <summary>
    /// Gets the DDT invoice identifier.
    /// </summary>
    public Optional<Guid?> DdtInvoiceId { get; init; }

    /// <summary>
    /// Gets the transaction code.
    /// </summary>
    public Optional<string?> TransactionCode { get; init; }

    /// <summary>
    /// Gets the transaction type (required).
    /// </summary>
    public Optional<string?> TransactionType { get; init; }

    /// <summary>
    /// Gets the payment provider.
    /// </summary>
    public Optional<string?> PaymentProvider { get; init; }

    /// <summary>
    /// Gets the amount.
    /// </summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the support subject.
    /// </summary>
    public Optional<string?> SupportSubject { get; init; }
}
