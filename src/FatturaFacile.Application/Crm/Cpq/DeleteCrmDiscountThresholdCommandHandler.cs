// <copyright file="DeleteCrmDiscountThresholdCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Handles <see cref="DeleteCrmDiscountThresholdCommand"/>.</summary>
/// <param name="thresholds">The records.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCrmDiscountThresholdCommandHandler(
    IRepository<CrmDiscountThreshold> thresholds,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCrmDiscountThresholdCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCrmDiscountThresholdCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCrmDiscountThresholdCommand request, CancellationToken cancellationToken)
    {
        var record = await thresholds.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmDiscountThreshold), request.Id);
        thresholds.Remove(record);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
