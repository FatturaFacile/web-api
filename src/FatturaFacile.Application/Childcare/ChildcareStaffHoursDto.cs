// <copyright file="ChildcareStaffHoursDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>The minutes worked by a staff member in a month.</summary>
/// <param name="UserId">The staff member.</param>
/// <param name="Name">The name.</param>
/// <param name="Shifts">The number of shifts.</param>
/// <param name="Minutes">The minutes worked.</param>
public sealed record ChildcareStaffHoursDto(Guid UserId, string? Name, int Shifts, int Minutes);
