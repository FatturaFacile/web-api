// <copyright file="ListDataSubjectRequestsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>Lists the requests of the data subjects by deadline.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">Only this status.</param>
/// <param name="Overdue">Only the open requests past their deadline.</param>
public sealed record ListDataSubjectRequestsQuery(GridRequest Grid, string? Status, bool Overdue) : IRequest<GridResult<DataSubjectRequestDto>>;
