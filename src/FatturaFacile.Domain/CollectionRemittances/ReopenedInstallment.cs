// <copyright file="ReopenedInstallment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CollectionRemittances;

/// <summary>
/// A receivable that is open again after a returned collection, table "collection_reopened_installments" (Laravel
/// "ReopenedInstallment"). The installments of the invoice stay as issued; the reopening is recorded here.
/// </summary>
/// <param name="originalInstallmentId">The installment.</param>
/// <param name="invoiceId">The invoice.</param>
/// <param name="customerId">The customer.</param>
/// <param name="dueDate">The new due date.</param>
/// <param name="amount">The amount open again.</param>
public sealed class ReopenedInstallment(Guid originalInstallmentId, Guid invoiceId, Guid customerId, DateOnly dueDate, decimal amount) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The receivable is open.</summary>
    public const string Reopened = "UNPAID_REOPENED";

    /// <summary>The money was recovered.</summary>
    public const string Recovered = "RECOVERED";

    /// <summary>A renewal bill took it over.</summary>
    public const string RenewedByEffect = "RENEWED_BY_EFFECT";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the installment.</summary>
    public Guid OriginalInstallmentId { get; } = originalInstallmentId;

    /// <summary>Gets the invoice.</summary>
    public Guid InvoiceId { get; } = invoiceId;

    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; } = customerId;

    /// <summary>Gets the new due date.</summary>
    public DateOnly DueDate { get; } = dueDate;

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; private set; } = amount;

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; } = Reopened;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Adds costs to the receivable.</summary>
    /// <param name="charges">The costs.</param>
    public void AddCharges(decimal charges) => Amount += charges;

    /// <summary>Closes the receivable.</summary>
    /// <param name="status">Recovered or taken over by a renewal.</param>
    public void Close(string status) => Status = status;
}
