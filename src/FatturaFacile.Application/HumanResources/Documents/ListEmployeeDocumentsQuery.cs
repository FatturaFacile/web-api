// <copyright file="ListEmployeeDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Documents;

/// <summary>Lists the current documents of an employee, newest first.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="Grid">The grid parameters.</param>
public sealed record ListEmployeeDocumentsQuery(Guid EmployeeId, GridRequest Grid) : IRequest<GridResult<EmployeeDocumentDto>>;
