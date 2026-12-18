// <copyright file="Shift.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>
/// A planned shift of an employee on a day. The instants are in UTC so that a shift across a clock change keeps its real length.
/// The employee is the personnel record: a planned employee may have no user account.
/// </summary>
public sealed class Shift : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the department the shift is planned for.</summary>
    public Guid? DepartmentId { get; set; }

    /// <summary>Gets or sets the shift type.</summary>
    public Guid ShiftTypeId { get; set; }

    /// <summary>Gets or sets the local day of the shift.</summary>
    public DateOnly WorkDate { get; set; }

    /// <summary>Gets or sets the start, in UTC.</summary>
    public DateTime? StartsAt { get; set; }

    /// <summary>Gets or sets the end, in UTC.</summary>
    public DateTime? EndsAt { get; set; }

    /// <summary>Gets or sets the unpaid break, in minutes.</summary>
    public int BreakMinutes { get; set; }

    /// <summary>Gets or sets the planned working minutes.</summary>
    public int PlannedMinutes { get; set; }

    /// <summary>Gets or sets the status (see <see cref="ShiftStatuses"/>).</summary>
    public string Status { get; set; } = ShiftStatuses.Draft;

    /// <summary>Gets or sets where the shift came from (see <see cref="ShiftSources"/>).</summary>
    public string Source { get; set; } = ShiftSources.Manual;

    /// <summary>Gets or sets the publication that made the shift visible.</summary>
    public Guid? ShiftPublicationId { get; set; }

    /// <summary>Gets or sets a note.</summary>
    public string? Note { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
