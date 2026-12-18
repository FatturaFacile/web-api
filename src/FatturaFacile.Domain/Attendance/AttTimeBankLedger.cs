// <copyright file="AttTimeBankLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Attendance;

/// <summary>
/// The running balances of an employee: the flexitime bank, the statutory overtime owed and the telework counters of the year. The
/// balances are the sum of the postings; the counters are recomputed from the timesheets.
/// </summary>
public sealed class AttTimeBankLedger : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the person.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the flexitime balance in minutes.</summary>
    public int GleitzeitBalanceMinutes { get; set; }

    /// <summary>Gets or sets the statutory overtime balance in minutes.</summary>
    public int UeberzeitArgBalanceMinutes { get; set; }

    /// <summary>Gets or sets the year of the telework counters.</summary>
    public int YtdYear { get; set; }

    /// <summary>Gets or sets the remote days of the year.</summary>
    public int TeleworkDaysYtd { get; set; }

    /// <summary>Gets or sets the days with worked time of the year.</summary>
    public int TotalWorkingDaysYtd { get; set; }

    /// <summary>Gets or sets the share of remote days in percent.</summary>
    public decimal TeleworkPercentageYtd { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
