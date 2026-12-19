// <copyright file="ListExitInterviewsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Lists the exit interviews, latest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="EmployeeId">The employee to list the interview of, or <see langword="null"/>.</param>
/// <param name="ReasonCode">The reason for leaving to list, or <see langword="null"/>.</param>
public sealed record ListExitInterviewsQuery(GridRequest Grid, Guid? EmployeeId, string? ReasonCode) : IRequest<GridResult<ExitInterviewDto>>;
