// <copyright file="GetRosterMatrixQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The roster matrix of a period, grouped by employee or by required role or skill.</summary>
/// <param name="PeriodId">The roster period.</param>
/// <param name="GroupBy">The grouping: employee (default) or role.</param>
public sealed record GetRosterMatrixQuery(Guid PeriodId, string? GroupBy) : IRequest<RosterMatrixDto>
{
    /// <summary>The grouping by employee.</summary>
    public const string ByEmployee = "employee";

    /// <summary>The grouping by required role or skill.</summary>
    public const string ByRole = "role";
}
