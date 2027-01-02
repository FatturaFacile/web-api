// <copyright file="GetCrmSegmentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Segments;

/// <summary>Handles <see cref="GetCrmSegmentQuery"/>.</summary>
/// <param name="segments">The segments.</param>
/// <param name="evaluator">The evaluator.</param>
public sealed class GetCrmSegmentQueryHandler(IRepository<CrmSegment> segments, CrmSegmentEvaluator evaluator)
    : IRequestHandler<GetCrmSegmentQuery, CrmSegmentDto>
{
    /// <inheritdoc/>
    public Task<CrmSegmentDto> Handle(GetCrmSegmentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmSegmentDto> HandleCoreAsync(GetCrmSegmentQuery request, CancellationToken cancellationToken)
    {
        var segment = await segments.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmSegment), request.Id);
        var members = await evaluator.MemberIdsAsync(segment, cancellationToken).ConfigureAwait(false);
        return CrmSegmentDto.From(segment, members.Count);
    }
}
