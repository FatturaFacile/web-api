// <copyright file="ListSurveyDispatchesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The invitations of the company, newest first.
/// </summary>
public sealed record ListSurveyDispatchesQuery : IRequest<GridPagedResult<SurveyDispatchDto>>
{
    /// <summary>Gets the status filter.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the event filter.</summary>
    public string? TriggerEvent { get; init; }

    /// <summary>Gets the customer filter.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the instrument filter.</summary>
    public string? SurveyType { get; init; }

    /// <summary>Gets the first day of creation.</summary>
    public DateOnly? From { get; init; }

    /// <summary>Gets the last day of creation.</summary>
    public DateOnly? To { get; init; }

    /// <summary>Gets the page, from 1.</summary>
    public int Page { get; init; } = 1;

    /// <summary>Gets the page size.</summary>
    public int PerPage { get; init; } = 25;
}
