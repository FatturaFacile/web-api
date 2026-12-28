// <copyright file="DeleteRetailPromotionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="DeleteRetailPromotionCommand"/>.</summary>
/// <param name="promotions">The promotions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRetailPromotionCommandHandler(IRepository<RetailPromotion> promotions, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteRetailPromotionCommand>
{
    /// <inheritdoc/>
    public Task Handle(DeleteRetailPromotionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(DeleteRetailPromotionCommand request, CancellationToken cancellationToken)
    {
        var promotion = await promotions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(RetailPromotion), request.Id);
        promotions.Remove(promotion);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
