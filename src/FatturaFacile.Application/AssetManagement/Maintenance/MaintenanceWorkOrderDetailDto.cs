// <copyright file="MaintenanceWorkOrderDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>A work order with the spare parts issued to it.</summary>
public sealed record MaintenanceWorkOrderDetailDto : MaintenanceWorkOrderDto
{
    /// <summary>Gets the spare parts, oldest first.</summary>
    public IReadOnlyList<WorkOrderPartDto> Parts { get; init; } = [];
}
