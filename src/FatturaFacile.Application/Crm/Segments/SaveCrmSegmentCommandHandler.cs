// <copyright file="SaveCrmSegmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Segments;

/// <summary>Handles <see cref="SaveCrmSegmentCommand"/>.</summary>
/// <param name="segments">The segments.</param>
/// <param name="evaluator">The evaluator.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveCrmSegmentCommandHandler(IRepository<CrmSegment> segments, CrmSegmentEvaluator evaluator, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCrmSegmentCommand, CrmSegmentDto>
{
    /// <inheritdoc/>
    public Task<CrmSegmentDto> Handle(SaveCrmSegmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmSegmentDto> HandleCoreAsync(SaveCrmSegmentCommand request, CancellationToken cancellationToken)
    {
        var segment = request.Id is { } id
            ? await segments.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(CrmSegment), id)
            : new CrmSegment { Entity = request.Entity! };
        segment.Name = request.Name ?? segment.Name;
        segment.Description = request.Description.HasValue ? request.Description.Value : segment.Description;
        segment.IsActive = request.IsActive ?? segment.IsActive;
        if (request.Filters is { } filters)
        {
            var json = filters.GetRawText();
            _ = CrmSegmentEvaluator.Read(segment.Entity, json);
            segment.Filters = json;
        }

        if (request.Id is null)
        {
            await segments.AddAsync(segment, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            segments.Update(segment);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var members = await evaluator.MemberIdsAsync(segment, cancellationToken).ConfigureAwait(false);
        return CrmSegmentDto.From(segment, members.Count);
    }
}
