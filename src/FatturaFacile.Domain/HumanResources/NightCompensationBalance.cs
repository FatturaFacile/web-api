// <copyright file="NightCompensationBalance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The night work compensation bank of an employee for a calendar year (ArG Art. 17b).</summary>
public sealed class NightCompensationBalance : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the user the working time belongs to.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the personnel record of the user, when there is one.</summary>
    public Guid? EmployeeId { get; set; }

    /// <summary>Gets or sets the calendar year.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the days with night work so far.</summary>
    public int YtdNightShifts { get; set; }

    /// <summary>Gets or sets a value indicating whether the employee is a regular night worker.</summary>
    public bool IsRegularNightWorker { get; set; }

    /// <summary>Gets or sets the minutes worked at night so far.</summary>
    public int TotalNightMinutes { get; set; }

    /// <summary>Gets or sets the compensatory rest minutes accrued.</summary>
    public int AccruedRestMinutes { get; set; }

    /// <summary>Gets or sets the compensatory rest minutes taken.</summary>
    public int TakenRestMinutes { get; set; }

    /// <summary>Gets or sets the compensatory rest minutes still to take.</summary>
    public int RemainingRestMinutes { get; set; }

    /// <summary>Gets or sets the night minutes the cash supplement is paid on.</summary>
    public int CashSupplementMinutes { get; set; }

    /// <summary>Gets or sets the compensation mode (see <see cref="NightCompensationModes"/>).</summary>
    public string CompensationMode { get; set; } = NightCompensationModes.Cash25Percent;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
