// <copyright file="DeleteRopaRecordCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Ropa;

/// <summary>
/// Handles <see cref="DeleteRopaRecordCommand"/> (a soft delete).
/// </summary>
/// <param name="records">The activity repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRopaRecordCommandHandler(IRepository<RopaRecord> records, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteRopaRecordCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteRopaRecordCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var record = await records.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(RopaRecord), id);
        records.Remove(record);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
