// <copyright file="ProductionOrderOperationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>An operation of a production order.</summary>
public sealed record ProductionOrderOperationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the sequence.</summary>
    public int Sequence { get; init; }

    /// <summary>Gets the code.</summary>
    public string OperationCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the work center.</summary>
    public Guid WorkCenterId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether a subcontractor performs it.</summary>
    public bool IsSubcontracted { get; init; }

    /// <summary>Gets the scheduled date.</summary>
    public DateOnly? ScheduledDate { get; init; }

    /// <summary>Gets the planned setup minutes.</summary>
    public decimal PlannedSetupMinutes { get; init; }

    /// <summary>Gets the planned run minutes.</summary>
    public decimal PlannedRunMinutes { get; init; }

    /// <summary>Gets the planned labour minutes.</summary>
    public decimal PlannedLaborMinutes { get; init; }

    /// <summary>Gets the actual setup minutes.</summary>
    public decimal ActualSetupMinutes { get; init; }

    /// <summary>Gets the actual run minutes.</summary>
    public decimal ActualRunMinutes { get; init; }

    /// <summary>Gets the actual labour minutes.</summary>
    public decimal ActualLaborMinutes { get; init; }

    /// <summary>Gets the labour rate.</summary>
    public decimal LaborRate { get; init; }

    /// <summary>Gets the overhead rate.</summary>
    public decimal OverheadRate { get; init; }

    /// <summary>Gets the labour cost.</summary>
    public decimal ActualLaborCost { get; init; }

    /// <summary>Gets the overhead cost.</summary>
    public decimal ActualOverheadCost { get; init; }

    /// <summary>Gets the good quantity.</summary>
    public decimal CompletedQuantity { get; init; }

    /// <summary>Gets the scrapped quantity.</summary>
    public decimal ScrappedQuantity { get; init; }
}
