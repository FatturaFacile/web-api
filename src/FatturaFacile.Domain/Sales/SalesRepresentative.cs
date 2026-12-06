// <copyright file="SalesRepresentative.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A sales representative, or agent (table "sales_representatives"): earns a commission on the invoices that carry it. No
/// endpoint of the legacy API creates one, so the rows come from the data migration or from a seed.
/// </summary>
public sealed class SalesRepresentative : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the short text columns.
    /// </summary>
    public const int ShortTextMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="SalesRepresentative"/> class.
    /// </summary>
    /// <param name="repCode">The code of the representative.</param>
    /// <param name="name">The name of the representative.</param>
    /// <param name="defaultCommissionRate">The commission rate, in percent, applied to the invoices of the representative.</param>
    /// <exception cref="ArgumentException">The code or the name is blank or too long.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The rate is negative.</exception>
    public SalesRepresentative(string repCode, string name, decimal defaultCommissionRate)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(defaultCommissionRate);
        RepCode = CatalogText.Required(repCode, ShortTextMaxLength, nameof(repCode));
        Name = CatalogText.Required(name, ShortTextMaxLength, nameof(name));
        DefaultCommissionRate = defaultCommissionRate;
        IsActive = true;
    }

    private SalesRepresentative()
    {
        RepCode = string.Empty;
        Name = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the user account of the representative, when it has one: it lets the user see the own statements and targets.
    /// </summary>
    public Guid? UserId { get; private set; }

    /// <summary>
    /// Gets the code of the representative.
    /// </summary>
    public string RepCode { get; }

    /// <summary>
    /// Gets the name of the representative.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the e-mail address.
    /// </summary>
    public string? Email { get; private set; }

    /// <summary>
    /// Gets the telephone number.
    /// </summary>
    public string? Phone { get; private set; }

    /// <summary>
    /// Gets the sales territory.
    /// </summary>
    public string? Territory { get; private set; }

    /// <summary>
    /// Gets the commission rate, in percent, applied when a commission accrues.
    /// </summary>
    public decimal DefaultCommissionRate { get; }

    /// <summary>
    /// Gets a value indicating whether the representative is active.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Gets the team of the representative, when it belongs to one.
    /// </summary>
    public Guid? SalesTeamId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Links the representative to a user account.
    /// </summary>
    /// <param name="userId">The user, or <see langword="null"/> to unlink.</param>
    public void LinkUser(Guid? userId) => UserId = userId;

    /// <summary>
    /// Puts the representative in a team.
    /// </summary>
    /// <param name="teamId">The team, or <see langword="null"/> to take the representative out of its team.</param>
    public void AssignToTeam(Guid? teamId) => SalesTeamId = teamId;

    /// <summary>
    /// Sets the contact data of the representative.
    /// </summary>
    /// <param name="email">The e-mail address, or <see langword="null"/>.</param>
    /// <param name="phone">The telephone number, or <see langword="null"/>.</param>
    /// <param name="territory">The territory, or <see langword="null"/>.</param>
    public void SetContact(string? email, string? phone, string? territory)
    {
        Email = CatalogText.Optional(email, ShortTextMaxLength, nameof(email));
        Phone = CatalogText.Optional(phone, ShortTextMaxLength, nameof(phone));
        Territory = CatalogText.Optional(territory, ShortTextMaxLength, nameof(territory));
    }

    /// <summary>
    /// Switches the representative on or off.
    /// </summary>
    /// <param name="isActive">Whether the representative is active.</param>
    public void SetActive(bool isActive) => IsActive = isActive;
}
