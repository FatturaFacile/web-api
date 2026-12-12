// <copyright file="CashRegister.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// A cash register of the company: a till with a running balance on a ledger account, closed day by day, table
/// "treasury_cash_registers" (Laravel "CashRegister").
/// </summary>
public sealed class CashRegister : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest code.</summary>
    public const int CodeMaxLength = 30;

    /// <summary>The longest name.</summary>
    public const int NameMaxLength = 150;

    /// <summary>
    /// Initializes a new instance of the <see cref="CashRegister"/> class.
    /// </summary>
    /// <param name="code">The code, unique in the tenant.</param>
    /// <param name="name">The name.</param>
    /// <param name="currency">The ISO 4217 currency.</param>
    /// <param name="glAccountId">The ledger account of the cash.</param>
    /// <param name="openingBalance">The cash the register starts with.</param>
    public CashRegister(string code, string name, string currency, Guid glAccountId, decimal openingBalance)
    {
        Code = CatalogText.Required(code, CodeMaxLength, nameof(code));
        Name = CatalogText.Required(name, NameMaxLength, nameof(name));
        Currency = CatalogText.Required(currency, 3, nameof(currency)).ToUpperInvariant();
        GlAccountId = glAccountId;
        OpeningBalance = openingBalance;
        CurrentBalance = openingBalance;
        IsActive = true;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CashRegister"/> class for the persistence layer.
    /// </summary>
    private CashRegister()
    {
        Code = string.Empty;
        Name = string.Empty;
        Currency = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the code.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; }

    /// <summary>
    /// Gets the ledger account of the cash.
    /// </summary>
    public Guid GlAccountId { get; }

    /// <summary>
    /// Gets the cash the register started with.
    /// </summary>
    public decimal OpeningBalance { get; }

    /// <summary>
    /// Gets the cash the register holds now.
    /// </summary>
    public decimal CurrentBalance { get; private set; }

    /// <summary>
    /// Gets the last day that was closed, or <see langword="null"/> when no day was closed yet.
    /// </summary>
    public DateOnly? LastClosedDate { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the register is in use.
    /// </summary>
    public bool IsActive { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Tells whether a day is closed: no movement can be dated on or before the last closed day.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns><see langword="true"/> when the day is closed.</returns>
    public bool IsClosedOn(DateOnly day) => LastClosedDate is { } closed && day <= closed;

    /// <summary>
    /// Adds a movement to the cash of the register.
    /// </summary>
    /// <param name="amount">The signed amount: positive for a receipt, negative for a payment.</param>
    public void ApplyMovement(decimal amount) => CurrentBalance += amount;

    /// <summary>
    /// Closes a day: the cash becomes what was counted.
    /// </summary>
    /// <param name="day">The closed day.</param>
    /// <param name="countedBalance">The cash counted in the till.</param>
    public void CloseDay(DateOnly day, decimal countedBalance)
    {
        CurrentBalance = countedBalance;
        LastClosedDate = day;
    }
}
