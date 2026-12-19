// <copyright file="ExpenseCardAccount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ExpenseManagement;

/// <summary>A corporate card of the company.</summary>
public sealed class ExpenseCardAccount : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee who holds the card.</summary>
    public Guid? EmployeeId { get; set; }

    /// <summary>Gets or sets the name of the card holder.</summary>
    public string HolderName { get; set; } = string.Empty;

    /// <summary>Gets or sets the last four digits of the card.</summary>
    public string CardLast4 { get; set; } = string.Empty;

    /// <summary>Gets or sets the issuer.</summary>
    public string? Issuer { get; set; }

    /// <summary>Gets or sets the currency of the statement.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets a value indicating whether the card is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
