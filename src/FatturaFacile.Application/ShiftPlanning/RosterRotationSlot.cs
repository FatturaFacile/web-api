// <copyright file="RosterRotationSlot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Who works which template on which day according to a rotation pattern.</summary>
/// <param name="EmployeeIndex">The position of the employee in the team.</param>
/// <param name="Date">The day.</param>
/// <param name="TemplateIndex">The position of the template in the rotation.</param>
public sealed record RosterRotationSlot(int EmployeeIndex, DateOnly Date, int TemplateIndex);
