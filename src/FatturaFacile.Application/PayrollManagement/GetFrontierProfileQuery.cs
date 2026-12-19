// <copyright file="GetFrontierProfileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Gets the frontier fiscal profile of an employee with the automatic eligibility check.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="Filter">The year.</param>
public sealed record GetFrontierProfileQuery(Guid EmployeeId, FrontierFilter Filter) : IQuery<FrontierProfileDto>, IFrontierFiltered;
