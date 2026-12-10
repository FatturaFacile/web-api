// <copyright file="DeletePromotionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Pricing.Promotions;

/// <summary>
/// Handles <see cref="DeletePromotionCommand"/>: the promotion is soft-deleted.
/// </summary>
/// <param name="promotions">The promotions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeletePromotionCommandHandler(IRepository<Promotion> promotions, IUnitOfWork unitOfWork) : IRequestHandler<DeletePromotionCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeletePromotionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeletePromotionCommand command, CancellationToken cancellationToken)
    {
        var promotion = await promotions.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw PricingErrors.Promotion();
        promotions.Remove(promotion);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
