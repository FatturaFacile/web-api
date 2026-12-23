// <copyright file="DeleteCustomsMasterRecordCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>Handles <see cref="DeleteCustomsMasterRecordCommand"/>.</summary>
/// <param name="records">The code tables.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCustomsMasterRecordCommandHandler(IRepository<CustomsMasterRecord> records, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCustomsMasterRecordCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCustomsMasterRecordCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCustomsMasterRecordCommand request, CancellationToken cancellationToken)
    {
        var row = await records.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) is { IsDeleted: false } found
            && string.Equals(found.DataType, request.DataType, StringComparison.Ordinal)
                ? found
                : throw CustomsErrors.MasterRecordNotFound();
        if (row.TenantId is null)
        {
            throw CustomsErrors.GenericRecordReadOnly();
        }

        records.Remove(row);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
