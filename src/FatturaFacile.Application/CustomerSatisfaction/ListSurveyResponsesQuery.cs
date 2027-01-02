// <copyright file="ListSurveyResponsesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The answers of the company, newest first.
/// </summary>
public sealed record ListSurveyResponsesQuery : IRequest<GridPagedResult<SurveyResponseDto>>
{
    /// <summary>Gets part of the comment.</summary>
    public string? Search { get; init; }

    /// <summary>Gets the instrument filter.</summary>
    public string? SurveyType { get; init; }

    /// <summary>Gets the detractor filter.</summary>
    public bool? IsDetractor { get; init; }

    /// <summary>Gets the customer filter.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the department filter.</summary>
    public string? DepartmentCode { get; init; }

    /// <summary>Gets the technician filter.</summary>
    public Guid? TechnicianId { get; init; }

    /// <summary>Gets the product line filter.</summary>
    public string? ProductLineCode { get; init; }

    /// <summary>Gets the branch filter.</summary>
    public string? BranchCode { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly? From { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly? To { get; init; }

    /// <summary>Gets the page, from 1.</summary>
    public int Page { get; init; } = 1;

    /// <summary>Gets the page size.</summary>
    public int PerPage { get; init; } = 25;
}
