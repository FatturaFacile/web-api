// <copyright file="ListGovRisksQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="ListGovRisksQuery"/>.</summary>
/// <param name="risks">The risks.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="rules">The risk rules.</param>
/// <param name="clock">The clock.</param>
public sealed class ListGovRisksQueryHandler(IRepository<GovRisk> risks, IGridQuery grid, GovernanceRisks rules, GovernanceClock clock) : IRequestHandler<ListGovRisksQuery, GridResult<GovRiskDto>>
{
    private const int MaxPerPage = 100;

    private static readonly GridColumnMap<GovRisk> Columns = new GridColumnMap<GovRisk>()
        .Add("id", r => r.Id)
        .Add("code", r => r.Code)
        .Add("title", r => r.Title)
        .Add("category", r => r.Category)
        .Add("status", r => r.Status)
        .Add("likelihood", r => r.Likelihood)
        .Add("impact", r => r.Impact)
        .Add("inherent_score", r => r.InherentScore)
        .Add("residual_score", r => r.ResidualScore)
        .Add("owner_id", r => r.OwnerId)
        .Add("next_review_date", r => r.NextReviewDate)
        .Add("created_at", r => r.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<GovRiskDto>> Handle(ListGovRisksQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    private static IQueryable<GovRisk> Matching(IQueryable<GovRisk> rows, string term) => rows.Where(r => r.Title.ToLower().Contains(term) || r.Code.ToLower().Contains(term));

    private async Task<GridResult<GovRiskDto>> HandleCoreAsync(ListGovRisksQuery request, CancellationToken cancellationToken)
    {
        var source = risks.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            source = source.Where(r => r.Status == request.Status);
        }

        if (!string.IsNullOrEmpty(request.Category))
        {
            source = source.Where(r => r.Category == request.Category);
        }

        if (!string.IsNullOrEmpty(request.OwnerId))
        {
            var owner = Guid.TryParse(request.OwnerId, out var parsed) ? parsed : Guid.Empty;
            source = source.Where(r => r.OwnerId == owner);
        }

        (int Min, int Max)? range = request.Rating switch
        {
            GovRiskRating.Low => (1, 4),
            GovRiskRating.Medium => (5, 9),
            GovRiskRating.High => (10, 14),
            GovRiskRating.Critical => (15, 25),
            _ => null,
        };
        if (range is { } bounds)
        {
            source = source.Where(r => r.InherentScore >= bounds.Min && r.InherentScore <= bounds.Max);
        }

        if (request.ReviewOverdue)
        {
            var (today, live) = (clock.Today, GovRiskStatuses.Live);
            source = source.Where(r => live.Contains(r.Status) && r.NextReviewDate < today);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            source = Matching(source, request.Search.Trim().ToLowerInvariant());
        }

        var bounded = request.Grid with { PerPage = Math.Min(request.Grid.PerPage, MaxPerPage) };
        var result = await grid.ExecuteAsync(source.OrderByDescending(r => r.InherentScore).ThenBy(r => r.Code), Columns, bounded, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<GovRiskDto>(result.Values!);
        }

        var page = result.Page!;
        var items = await rules.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<GovRiskDto>([.. items], page.Total, page.CurrentPage, page.PerPage));
    }
}
