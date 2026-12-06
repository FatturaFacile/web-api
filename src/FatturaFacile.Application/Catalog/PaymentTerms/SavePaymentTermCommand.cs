// <copyright file="SavePaymentTermCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Catalog.PaymentTerms;

/// <summary>
/// Creates a payment term ("POST /api/v1/catalog/payment-terms") or updates the supplied fields of one
/// ("PUT|PATCH /api/v1/catalog/payment-terms/{id}"), like Laravel "StorePaymentTermRequest".
/// </summary>
/// <param name="Id">The term to update, or <see langword="null"/> to create one.</param>
public sealed record SavePaymentTermCommand(Guid? Id = null) : ICommand<PaymentTermDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the code (required on creation, at most 20 characters, unique per tenant).
    /// </summary>
    public Optional<string?> Code { get; init; }

    /// <summary>
    /// Gets the name (required on creation, at most 100 characters).
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the net days (0 to 365); a null value restores 30.
    /// </summary>
    public Optional<int?> Days { get; init; }

    /// <summary>
    /// Gets a value indicating whether the due date moves to the end of the month; a null value means no.
    /// </summary>
    public Optional<bool?> EndOfMonth { get; init; }

    /// <summary>
    /// Gets the early-payment discount percentage (greater than 0, at most 100); required with the discount days.
    /// </summary>
    public Optional<decimal?> DiscountPercent { get; init; }

    /// <summary>
    /// Gets the days within which the discount applies; required with the discount percentage.
    /// </summary>
    public Optional<int?> DiscountDays { get; init; }

    /// <summary>
    /// Gets the SDI payment-terms code: "TP01", "TP02" or "TP03".
    /// </summary>
    public Optional<string?> SdiTermsCode { get; init; }

    /// <summary>
    /// Gets the installments; when supplied they replace the stored ones, and null or an empty list removes them.
    /// </summary>
    public Optional<IReadOnlyList<PaymentTermInstallmentInput>?> Installments { get; init; }
}
