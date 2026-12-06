// <copyright file="PaymentTermInstallment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Catalog;

/// <summary>
/// One installment of a payment term (table "payment_term_installments"): the share of the amount and the days after
/// the base date. The tenant is copied from the parent term; installments are not filtered by tenant themselves.
/// </summary>
/// <param name="paymentTermId">The owning payment term.</param>
/// <param name="tenantId">The tenant of the owning payment term.</param>
/// <param name="sequence">The 1-based position.</param>
/// <param name="percent">The share of the amount (greater than 0, at most 100).</param>
/// <param name="days">The days after the base date (0 to <see cref="PaymentTerm.MaxDays"/>).</param>
public sealed class PaymentTermInstallment(Guid paymentTermId, Guid? tenantId, int sequence, decimal percent, int days) : BaseEnterpriseEntity
{
    /// <summary>
    /// Gets the owning payment term.
    /// </summary>
    public Guid PaymentTermId { get; } = paymentTermId;

    /// <summary>
    /// Gets the tenant of the owning payment term, or <see langword="null"/> for a shared term.
    /// </summary>
    public Guid? TenantId { get; } = tenantId;

    /// <summary>
    /// Gets the 1-based position.
    /// </summary>
    public int Sequence { get; } = sequence;

    /// <summary>
    /// Gets the share of the amount, in percent.
    /// </summary>
    public decimal Percent { get; } = percent is > 0 and <= 100
        ? percent
        : throw new ArgumentOutOfRangeException(nameof(percent), percent, "The percentage must be greater than 0 and at most 100.");

    /// <summary>
    /// Gets the days after the base date.
    /// </summary>
    public int Days { get; } = days is >= 0 and <= PaymentTerm.MaxDays
        ? days
        : throw new ArgumentOutOfRangeException(nameof(days), days, "The days must be between 0 and 365.");
}
