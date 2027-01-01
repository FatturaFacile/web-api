// <copyright file="DeleteCrmSegmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Segments;

/// <summary>Handles <see cref="DeleteCrmSegmentCommand"/>.</summary>
/// <param name="segments">The segments.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCrmSegmentCommandHandler(IRepository<CrmSegment> segments, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCrmSegmentCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCrmSegmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCrmSegmentCommand request, CancellationToken cancellationToken)
    {
        var segment = await segments.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmSegment), request.Id);
        segments.Remove(segment);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
