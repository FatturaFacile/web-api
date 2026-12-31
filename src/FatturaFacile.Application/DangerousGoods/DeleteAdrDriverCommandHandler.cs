// <copyright file="DeleteAdrDriverCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Deletes a driver certificate.</summary>
/// <param name="drivers">The drivers dependency.</param>
/// <param name="unitOfWork">The unitOfWork dependency.</param>
public sealed class DeleteAdrDriverCommandHandler(
    IRepository<AdrDriverCertificate> drivers,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteAdrDriverCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteAdrDriverCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteAdrDriverCommand request, CancellationToken cancellationToken)
    {
        drivers.Remove(await drivers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw DangerousGoodsErrors.NotFound("dg_driver_not_found"));
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
