// <copyright file="ShiftPlanContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using HrEmployeeRecord = FatturaFacile.Domain.HumanResources.Employee;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>What a generation reads about the assigned employees, the sequences, the types, the exceptions and the leave of a period.</summary>
/// <param name="Employees">The employees by identifier.</param>
/// <param name="Cantons">The canton of the recording profile by user.</param>
/// <param name="Sequences">The sequences by identifier.</param>
/// <param name="Types">The shift types by identifier.</param>
/// <param name="Exceptions">The exceptions of the period.</param>
/// <param name="Taken">The employee, day and type of the shifts that exist, and of the ones the generation adds.</param>
/// <param name="Leave">The days of approved leave by employee.</param>
public sealed record ShiftPlanContext(
    IReadOnlyDictionary<Guid, HrEmployeeRecord> Employees,
    IReadOnlyDictionary<Guid, string?> Cantons,
    IReadOnlyDictionary<Guid, ShiftSequence> Sequences,
    IReadOnlyDictionary<Guid, ShiftType> Types,
    IReadOnlyList<ShiftException> Exceptions,
    ISet<(Guid Employee, DateOnly Day, Guid Type)> Taken,
    IReadOnlySet<(Guid Employee, DateOnly Day)> Leave);
