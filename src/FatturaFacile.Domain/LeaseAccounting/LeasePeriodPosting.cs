// <copyright file="LeasePeriodPosting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.LeaseAccounting;

/// <summary>The posting of one period of a lease (Laravel "lease_period_postings").</summary>
public sealed class LeasePeriodPosting : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the lease.</summary>
    public Guid LeaseContractId { get; set; }

    /// <summary>Gets or sets the schedule row.</summary>
    public Guid ScheduleLineId { get; set; }

    /// <summary>Gets or sets the month number.</summary>
    public int PeriodNumber { get; set; }

    /// <summary>Gets or sets the posting date.</summary>
    public DateOnly PostingDate { get; set; }

    /// <summary>Gets or sets the journal entry.</summary>
    public Guid JournalEntryId { get; set; }

    /// <summary>Gets or sets the interest posted.</summary>
    public decimal Interest { get; set; }

    /// <summary>Gets or sets the depreciation posted.</summary>
    public decimal Depreciation { get; set; }

    /// <summary>Gets or sets the payment posted.</summary>
    public decimal Payment { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
