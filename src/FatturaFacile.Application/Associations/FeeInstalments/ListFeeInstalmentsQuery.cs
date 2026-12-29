// <copyright file="ListFeeInstalmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.FeeInstalments;

/// <summary>Lists the instalments.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status filter.</param>
/// <param name="DueBefore">The latest due date.</param>
/// <param name="MemberId">The member filter.</param>
public sealed record ListFeeInstalmentsQuery(GridRequest Grid, string? Status, DateOnly? DueBefore, Guid? MemberId) : IRequest<GridResult<FeeInstalmentListItemDto>>;
