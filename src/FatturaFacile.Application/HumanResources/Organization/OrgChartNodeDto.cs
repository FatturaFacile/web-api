// <copyright file="OrgChartNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>A department of the organisation chart.</summary>
/// <param name="DepartmentId">The department.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="ParentId">The parent department.</param>
/// <param name="ManagerEmployeeId">The manager.</param>
/// <param name="Headcount">The number of employees.</param>
/// <param name="TeamsCount">The number of teams.</param>
/// <param name="PositionsCount">The number of positions.</param>
public sealed record OrgChartNodeDto(Guid DepartmentId, string Code, string Name, Guid? ParentId, Guid? ManagerEmployeeId, int Headcount, int TeamsCount, int PositionsCount);
