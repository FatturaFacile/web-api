// <copyright file="GetPayrollTimeViewQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Reads the working time of a user in a period as the payroll may read it.</summary>
/// <param name="EmployeeId">The user, or null for the current user.</param>
/// <param name="From">The first local day, inclusive.</param>
/// <param name="To">The last local day, inclusive.</param>
public sealed record GetPayrollTimeViewQuery(Guid? EmployeeId, DateOnly? From, DateOnly? To) : IRequest<PayrollTimeViewDto>;
