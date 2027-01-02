// <copyright file="ListCrmSegmentMembersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Segments;

/// <summary>Handles <see cref="ListCrmSegmentMembersQuery"/>.</summary>
/// <param name="segments">The segments.</param>
/// <param name="evaluator">The evaluator.</param>
public sealed class ListCrmSegmentMembersQueryHandler(IRepository<CrmSegment> segments, CrmSegmentEvaluator evaluator)
    : IRequestHandler<ListCrmSegmentMembersQuery, GridPagedResult<CrmSegmentMemberDto>>
{
    private const int LargestPage = 200;

    /// <inheritdoc/>
    public Task<GridPagedResult<CrmSegmentMemberDto>> Handle(ListCrmSegmentMembersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<CrmSegmentMemberDto>> HandleCoreAsync(ListCrmSegmentMembersQuery request, CancellationToken cancellationToken)
    {
        var segment = await segments.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmSegment), request.Id);
        var members = await evaluator.MembersAsync(segment, cancellationToken).ConfigureAwait(false);
        var size = Math.Clamp(request.PerPage, 1, LargestPage);
        var page = Math.Max(1, request.Page);
        var skip = (int)Math.Min((long)(page - 1) * size, members.Count);
        return new GridPagedResult<CrmSegmentMemberDto>([.. members.Skip(skip).Take(size)], members.Count, page, size);
    }
}
