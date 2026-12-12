// <copyright file="CashMovement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// A receipt or a payment of a cash register, table "treasury_cash_movements" (Laravel "CashMovement"). The client key makes a retried
/// request return the movement already recorded.
/// </summary>
public sealed class CashMovement : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest description.</summary>
    public const int DescriptionMaxLength = 255;

    /// <summary>The longest reference.</summary>
    public const int ReferenceMaxLength = 100;

    /// <summary>The longest client key.</summary>
    public const int IdempotencyKeyMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="CashMovement"/> class.
    /// </summary>
    /// <param name="cashRegisterId">The cash register.</param>
    /// <param name="movementDate">The day of the movement.</param>
    /// <param name="direction">The direction, see <see cref="CashMovementDirections"/>.</param>
    /// <param name="paymentMethod">The payment method, see <see cref="CashPaymentMethods"/>.</param>
    /// <param name="amount">The positive amount.</param>
    /// <param name="counterAccountId">The ledger account the other side of the movement is booked on.</param>
    /// <param name="description">The description.</param>
    /// <param name="reference">The reference (a receipt number), if any.</param>
    /// <param name="idempotencyKey">The client key, unique in the tenant.</param>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of the record, as the Laravel table holds them.")]
    public CashMovement(
        Guid cashRegisterId,
        DateOnly movementDate,
        string direction,
        string paymentMethod,
        decimal amount,
        Guid counterAccountId,
        string description,
        string? reference,
        string idempotencyKey)
    {
        CashRegisterId = cashRegisterId;
        MovementDate = movementDate;
        Direction = CatalogText.Required(direction, 3, nameof(direction));
        PaymentMethod = CatalogText.Required(paymentMethod, 20, nameof(paymentMethod));
        Amount = amount;
        CounterAccountId = counterAccountId;
        Description = CatalogText.Required(description, DescriptionMaxLength, nameof(description));
        Reference = CatalogText.Optional(reference, ReferenceMaxLength, nameof(reference));
        IdempotencyKey = CatalogText.Required(idempotencyKey, IdempotencyKeyMaxLength, nameof(idempotencyKey));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CashMovement"/> class for the persistence layer.
    /// </summary>
    private CashMovement()
    {
        Direction = string.Empty;
        PaymentMethod = string.Empty;
        Description = string.Empty;
        IdempotencyKey = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the cash register.
    /// </summary>
    public Guid CashRegisterId { get; }

    /// <summary>
    /// Gets the day of the movement.
    /// </summary>
    public DateOnly MovementDate { get; }

    /// <summary>
    /// Gets the direction, see <see cref="CashMovementDirections"/>.
    /// </summary>
    public string Direction { get; }

    /// <summary>
    /// Gets the payment method, see <see cref="CashPaymentMethods"/>.
    /// </summary>
    public string PaymentMethod { get; }

    /// <summary>
    /// Gets the positive amount.
    /// </summary>
    public decimal Amount { get; }

    /// <summary>
    /// Gets the ledger account of the other side of the movement.
    /// </summary>
    public Guid CounterAccountId { get; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string Description { get; }

    /// <summary>
    /// Gets the reference, or <see langword="null"/>.
    /// </summary>
    public string? Reference { get; }

    /// <summary>
    /// Gets the client key.
    /// </summary>
    public string IdempotencyKey { get; }

    /// <summary>
    /// Gets the journal entry the movement posted, or <see langword="null"/> before it is posted.
    /// </summary>
    public Guid? JournalEntryId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Links the journal entry the movement posted.
    /// </summary>
    /// <param name="journalEntryId">The journal entry.</param>
    public void LinkJournal(Guid journalEntryId) => JournalEntryId = journalEntryId;
}
