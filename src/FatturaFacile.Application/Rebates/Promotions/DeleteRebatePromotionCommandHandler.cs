// <copyright file="DeleteRebatePromotionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Promotions;

/// <summary>
/// Handles <see cref="DeleteRebatePromotionCommand"/>.
/// </summary>
/// <param name="promotions">The promotions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRebatePromotionCommandHandler(IRepository<RebatePromotion> promotions, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteRebatePromotionCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteRebatePromotionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteRebatePromotionCommand command, CancellationToken cancellationToken)
    {
        var promotion = await promotions.GetByIdAsync(command.PromotionId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.PromotionNotFound();
        promotions.Remove(promotion);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
