// <copyright file="HcmDepartmentCountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Hcm;

/// <summary>The headcount of a department.</summary>
/// <param name="DepartmentId">The department; none for the employees without one.</param>
/// <param name="DepartmentName">The name of the department.</param>
/// <param name="Headcount">The employees.</param>
public sealed record HcmDepartmentCountDto(Guid? DepartmentId, string? DepartmentName, int Headcount);
