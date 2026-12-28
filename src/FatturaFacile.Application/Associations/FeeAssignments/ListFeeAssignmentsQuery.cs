// <copyright file="ListFeeAssignmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.FeeAssignments;

/// <summary>Lists the fees assigned.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="MemberId">The member filter.</param>
/// <param name="CourseId">The course filter.</param>
/// <param name="Status">The status filter.</param>
public sealed record ListFeeAssignmentsQuery(
    GridRequest Grid,
    Guid? MemberId,
    Guid? CourseId,
    string? Status) : IRequest<GridResult<FeeAssignmentDto>>;
