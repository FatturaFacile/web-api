// <copyright file="ListSurveyResponsesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Lists the answers.
/// </summary>
/// <param name="responses">The answers.</param>
/// <param name="executor">The query executor.</param>
/// <param name="views">The views.</param>
public sealed class ListSurveyResponsesQueryHandler(IRepository<SurveyResponse> responses, IQueryExecutor executor, SurveyAnswerViews views)
    : IRequestHandler<ListSurveyResponsesQuery, GridPagedResult<SurveyResponseDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<SurveyResponseDto>> Handle(ListSurveyResponsesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Performance", "CA1862:Use the 'StringComparison' method overloads", Justification = "The comparison is translated to SQL.")]
    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The comparison is translated to SQL.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture", Justification = "The comparison is translated to SQL.")]
    [SuppressMessage("Globalization", "MA0011:IFormatProvider is missing", Justification = "The comparison is translated to SQL.")]
    private static IQueryable<SurveyResponse> ByContent(IQueryable<SurveyResponse> query, ListSurveyResponsesQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim().ToLowerInvariant();
            query = query.Where(r => r.CommentText != null && r.CommentText.ToLower().Contains(term));
        }

        if (!string.IsNullOrEmpty(request.SurveyType))
        {
            query = query.Where(r => r.SurveyType == request.SurveyType);
        }

        if (request.IsDetractor is { } detractor)
        {
            query = query.Where(r => r.IsDetractor == detractor);
        }

        if (request.CustomerId is { } customer)
        {
            query = query.Where(r => r.CustomerId == customer);
        }

        return query;
    }

    private static IQueryable<SurveyResponse> ByDimension(IQueryable<SurveyResponse> query, ListSurveyResponsesQuery request)
    {
        if (!string.IsNullOrEmpty(request.DepartmentCode))
        {
            query = query.Where(r => r.DepartmentCode == request.DepartmentCode);
        }

        if (request.TechnicianId is { } technician)
        {
            query = query.Where(r => r.TechnicianId == technician);
        }

        if (!string.IsNullOrEmpty(request.ProductLineCode))
        {
            query = query.Where(r => r.ProductLineCode == request.ProductLineCode);
        }

        if (!string.IsNullOrEmpty(request.BranchCode))
        {
            query = query.Where(r => r.BranchCode == request.BranchCode);
        }

        return query;
    }

    private static IQueryable<SurveyResponse> ByPeriod(IQueryable<SurveyResponse> query, ListSurveyResponsesQuery request)
    {
        if (request.From is { } from)
        {
            var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(r => r.InitialClickedAt >= start);
        }

        if (request.To is { } to)
        {
            var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(r => r.InitialClickedAt < end);
        }

        return query;
    }

    private async Task<GridPagedResult<SurveyResponseDto>> HandleCoreAsync(ListSurveyResponsesQuery request, CancellationToken cancellationToken)
    {
        var query = ByPeriod(ByDimension(ByContent(responses.Query(), request), request), request);
        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(
            query.OrderByDescending(r => r.InitialClickedAt).ThenByDescending(r => r.Id).Skip((request.Page - 1) * request.PerPage).Take(request.PerPage),
            cancellationToken).ConfigureAwait(false);
        var items = await views.ResponsesAsync(rows, cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<SurveyResponseDto>(items, total, request.Page, request.PerPage);
    }
}
