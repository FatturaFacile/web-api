// <copyright file="ListDossiersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Lists employee dossiers.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">Employment status.</param>
/// <param name="LegalEntityId">Legal entity.</param>
/// <param name="DepartmentId">Department.</param>
/// <param name="Search">Name or employee number.</param>
public sealed record ListDossiersQuery(GridRequest Grid, string? Status, Guid? LegalEntityId, Guid? DepartmentId, string? Search) : IRequest<GridResult<EmployeeDossierDto>>;
