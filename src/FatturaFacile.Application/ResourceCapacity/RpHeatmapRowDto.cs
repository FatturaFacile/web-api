// <copyright file="RpHeatmapRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>An employee of the capacity heatmap with a cell for every period.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="EmployeeName">The employee name.</param>
/// <param name="DepartmentId">The department.</param>
/// <param name="DepartmentName">The department name.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="WeeklyContractHours">The contractual weekly hours.</param>
/// <param name="Cells">The cells, in the order of the periods.</param>
public sealed record RpHeatmapRowDto(
    Guid EmployeeId,
    string EmployeeName,
    Guid? DepartmentId,
    string? DepartmentName,
    Guid? CostCenterId,
    decimal WeeklyContractHours,
    IReadOnlyList<RpLoadCellDto> Cells);
