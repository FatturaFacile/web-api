// <copyright file="GetEmployeeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Employees;

/// <summary>Reads one employee.</summary>
/// <param name="Id">The employee.</param>
public sealed record GetEmployeeQuery(Guid Id) : IRequest<EmployeeDto>;
