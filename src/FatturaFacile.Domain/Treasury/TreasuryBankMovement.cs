// <copyright file="TreasuryBankMovement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// A movement the treasury posts on its own: a transfer between two bank accounts, a bank fee or interest, table
/// "treasury_bank_movements" (Laravel "TreasuryBankMovement"). The client key makes a retried request return the movement already
/// recorded.
/// </summary>
public sealed class TreasuryBankMovement : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest description.</summary>
    public const int DescriptionMaxLength = 255;

    /// <summary>The longest client key.</summary>
    public const int IdempotencyKeyMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="TreasuryBankMovement"/> class.
    /// </summary>
    /// <param name="movementType">The type, see <see cref="TreasuryMovementTypes"/>.</param>
    /// <param name="bankAccountId">The bank account the money leaves (a transfer) or the account of the charge.</param>
    /// <param name="counterBankAccountId">The bank account the money reaches (a transfer), or <see langword="null"/>.</param>
    /// <param name="amount">The positive amount.</param>
    /// <param name="currency">The ISO 4217 currency.</param>
    /// <param name="movementDate">The day of the movement.</param>
    /// <param name="idempotencyKey">The client key, unique in the tenant.</param>
    public TreasuryBankMovement(string movementType, Guid bankAccountId, Guid? counterBankAccountId, decimal amount, string currency, DateOnly movementDate, string idempotencyKey)
    {
        MovementType = CatalogText.Required(movementType, 20, nameof(movementType));
        BankAccountId = bankAccountId;
        CounterBankAccountId = counterBankAccountId;
        Amount = amount;
        Currency = CatalogText.Required(currency, 3, nameof(currency)).ToUpperInvariant();
        MovementDate = movementDate;
        Description = string.Empty;
        IdempotencyKey = CatalogText.Required(idempotencyKey, IdempotencyKeyMaxLength, nameof(idempotencyKey));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TreasuryBankMovement"/> class for the persistence layer.
    /// </summary>
    private TreasuryBankMovement()
    {
        MovementType = string.Empty;
        Currency = string.Empty;
        Description = string.Empty;
        IdempotencyKey = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the type, see <see cref="TreasuryMovementTypes"/>.
    /// </summary>
    public string MovementType { get; }

    /// <summary>
    /// Gets the bank account of the movement (the paying one of a transfer).
    /// </summary>
    public Guid BankAccountId { get; }

    /// <summary>
    /// Gets the receiving bank account of a transfer, or <see langword="null"/>.
    /// </summary>
    public Guid? CounterBankAccountId { get; }

    /// <summary>
    /// Gets the positive amount.
    /// </summary>
    public decimal Amount { get; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; }

    /// <summary>
    /// Gets the day of the movement.
    /// </summary>
    public DateOnly MovementDate { get; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string Description { get; private set; }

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

    /// <summary>
    /// Sets the description, cut to <see cref="DescriptionMaxLength"/> characters.
    /// </summary>
    /// <param name="text">The description.</param>
    public void Describe(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        Description = text.Length > DescriptionMaxLength ? text[..DescriptionMaxLength] : text;
    }
}
