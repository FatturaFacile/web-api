// <copyright file="TravelTripExpense.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Travel;

/// <summary>The link between a trip and an expense of the expenses feature; an expense settles at most one trip.</summary>
public sealed class TravelTripExpense : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the trip.</summary>
    public Guid TripId { get; set; }

    /// <summary>Gets or sets the expense (checked by the application, not by a foreign key).</summary>
    public Guid ExpenseId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
