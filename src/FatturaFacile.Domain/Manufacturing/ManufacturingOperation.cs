// <copyright file="ManufacturingOperation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A step of a routing on a work center, or bought from a subcontractor.</summary>
public sealed class ManufacturingOperation : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the routing.</summary>
    public Guid RoutingId { get; set; }

    /// <summary>Gets or sets the position in the routing.</summary>
    public int Sequence { get; set; }

    /// <summary>Gets or sets the operation code.</summary>
    public string OperationCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the work center.</summary>
    public Guid WorkCenterId { get; set; }

    /// <summary>Gets or sets the preferred machine of the work center.</summary>
    public Guid? MachineCenterId { get; set; }

    /// <summary>Gets or sets the kind of operation.</summary>
    public string OperationType { get; set; } = ManufacturingVocabulary.InternalMachining;

    /// <summary>Gets or sets the setup minutes of a lot.</summary>
    public decimal SetupTimeMinutes { get; set; }

    /// <summary>Gets or sets the run minutes per unit.</summary>
    public decimal RunTimeMinutesPerUnit { get; set; }

    /// <summary>Gets or sets the labor minutes per unit; the run time when zero.</summary>
    public decimal LaborTimeMinutesPerUnit { get; set; }

    /// <summary>Gets or sets the queue minutes before the operation.</summary>
    public decimal QueueTimeMinutes { get; set; }

    /// <summary>Gets or sets the wait minutes.</summary>
    public decimal WaitTimeMinutes { get; set; }

    /// <summary>Gets or sets the teardown minutes.</summary>
    public decimal TeardownTimeMinutes { get; set; }

    /// <summary>Gets or sets the wait minutes after the operation.</summary>
    public decimal PostOperationWaitMinutes { get; set; }

    /// <summary>Gets or sets the minutes to move to the next operation.</summary>
    public decimal MoveTimeMinutes { get; set; }

    /// <summary>Gets or sets the quantity after which the next operation may start.</summary>
    public decimal? OverlapTransferBatchQty { get; set; }

    /// <summary>Gets or sets the number of operators.</summary>
    public int RequiredOperators { get; set; } = 1;

    /// <summary>Gets or sets the work centers that can replace the work center.</summary>
    public IList<Guid> AlternateWorkCenterIds { get; set; } = [];

    /// <summary>Gets or sets the subcontractor.</summary>
    public Guid? SubcontractorContactId { get; set; }

    /// <summary>Gets or sets the agreed cost of a subcontracted unit.</summary>
    public decimal SubcontractUnitCost { get; set; }

    /// <summary>Gets a value indicating whether the operation is bought from a subcontractor.</summary>
    public bool IsSubcontracted => string.Equals(OperationType, ManufacturingVocabulary.ExternalSubcontracting, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Gets the machine minutes of a lot: setup plus run; none when subcontracted.</summary>
    /// <param name="quantity">The lot.</param>
    /// <returns>The minutes.</returns>
    public decimal MachineMinutesFor(decimal quantity) => IsSubcontracted ? 0m : SetupTimeMinutes + (RunTimeMinutesPerUnit * quantity);

    /// <summary>Gets the labor minutes of a lot: setup plus labor time; none when subcontracted.</summary>
    /// <param name="quantity">The lot.</param>
    /// <returns>The minutes.</returns>
    public decimal LaborMinutesFor(decimal quantity)
    {
        var perUnit = LaborTimeMinutesPerUnit > 0m ? LaborTimeMinutesPerUnit : RunTimeMinutesPerUnit;
        return IsSubcontracted ? 0m : SetupTimeMinutes + (perUnit * quantity);
    }
}
