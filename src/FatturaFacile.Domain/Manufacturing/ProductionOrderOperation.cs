// <copyright file="ProductionOrderOperation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>An operation of a production order, copied from the routing at release.</summary>
public sealed class ProductionOrderOperation : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Not yet confirmed.</summary>
    public const string Pending = "pending";

    /// <summary>Partly confirmed.</summary>
    public const string Running = "in_progress";

    /// <summary>Finally confirmed.</summary>
    public const string Done = "completed";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the order.</summary>
    public Guid ProductionOrderId { get; set; }

    /// <summary>Gets or sets the routing operation.</summary>
    public Guid? OperationId { get; set; }

    /// <summary>Gets or sets the sequence.</summary>
    public int Sequence { get; set; }

    /// <summary>Gets or sets the code.</summary>
    public string OperationCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the work center.</summary>
    public Guid WorkCenterId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = Pending;

    /// <summary>Gets or sets the planned setup minutes.</summary>
    public decimal PlannedSetupMinutes { get; set; }

    /// <summary>Gets or sets the planned run minutes.</summary>
    public decimal PlannedRunMinutes { get; set; }

    /// <summary>Gets or sets the planned labour minutes.</summary>
    public decimal PlannedLaborMinutes { get; set; }

    /// <summary>Gets or sets the actual setup minutes.</summary>
    public decimal ActualSetupMinutes { get; set; }

    /// <summary>Gets or sets the actual run minutes.</summary>
    public decimal ActualRunMinutes { get; set; }

    /// <summary>Gets or sets the actual labour minutes.</summary>
    public decimal ActualLaborMinutes { get; set; }

    /// <summary>Gets or sets the hourly labour rate.</summary>
    public decimal LaborRate { get; set; }

    /// <summary>Gets or sets the hourly overhead rate.</summary>
    public decimal OverheadRate { get; set; }

    /// <summary>Gets or sets the labour cost absorbed.</summary>
    public decimal ActualLaborCost { get; set; }

    /// <summary>Gets or sets the overhead cost absorbed.</summary>
    public decimal ActualOverheadCost { get; set; }

    /// <summary>Gets or sets a value indicating whether a subcontractor performs it.</summary>
    public bool IsSubcontracted { get; set; }

    /// <summary>Gets or sets the subcontracting cost of a unit.</summary>
    public decimal SubcontractUnitCost { get; set; }

    /// <summary>Gets or sets the good quantity.</summary>
    public decimal CompletedQuantity { get; set; }

    /// <summary>Gets or sets the scrapped quantity.</summary>
    public decimal ScrappedQuantity { get; set; }

    /// <summary>Gets or sets the scheduled date.</summary>
    public DateOnly? ScheduledDate { get; set; }

    /// <summary>Gets or sets when work started.</summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>Gets or sets when it was finished.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Gets the planned machine minutes not yet confirmed.</summary>
    public decimal RemainingMinutes => Math.Max(0m, PlannedSetupMinutes + PlannedRunMinutes - ActualSetupMinutes - ActualRunMinutes);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
