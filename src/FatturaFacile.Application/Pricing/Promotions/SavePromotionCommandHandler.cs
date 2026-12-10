// <copyright file="SavePromotionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Pricing.Promotions;

/// <summary>
/// Handles <see cref="SavePromotionCommand"/> (Laravel "PricingCrudController::store" and "update" on the promotions).
/// </summary>
/// <param name="promotions">The promotions.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SavePromotionCommandHandler(
    IRepository<Promotion> promotions,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork) : IRequestHandler<SavePromotionCommand, PromotionDto>
{
    /// <inheritdoc/>
    public Task<PromotionDto> Handle(SavePromotionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(Promotion promotion, SavePromotionCommand command)
    {
        if (command.Code.HasValue || command.Name.HasValue)
        {
            promotion.Describe(command.Code.Or(promotion.Code)!, command.Name.Or(promotion.Name)!);
        }

        if (command.Type.HasValue || command.Rules.HasValue)
        {
            var rules = command.Rules.Value is { } sent ? sent.GetRawText() : promotion.Rules;
            promotion.SetReward(command.Type.Or(promotion.Type)!, rules);
        }

        if (command.ValidFrom.HasValue || command.ValidTo.HasValue)
        {
            promotion.SetValidity(
                command.ValidFrom.HasValue ? command.ValidFrom.Value : promotion.ValidFrom,
                command.ValidTo.HasValue ? command.ValidTo.Value : promotion.ValidTo);
        }

        if (command.IsStackable.HasValue || command.IsActive.HasValue)
        {
            promotion.SetFlags(
                command.IsStackable.Or(promotion.IsStackable) ?? promotion.IsStackable,
                command.IsActive.Or(promotion.IsActive) ?? promotion.IsActive);
        }
    }

    private async Task<PromotionDto> HandleCoreAsync(SavePromotionCommand command, CancellationToken cancellationToken)
    {
        Promotion promotion;
        if (command.Id is { } id)
        {
            promotion = await promotions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PricingErrors.Promotion();
            Apply(promotion, command);
            promotions.Update(promotion);
        }
        else
        {
            promotion = new Promotion(command.Code.Value!, command.Name.Value!, command.Type.Value!, command.Rules.Value!.Value.GetRawText());
            promotion.AssignTenant(tenants.TenantId);
            Apply(promotion, command);
            await promotions.AddAsync(promotion, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PromotionPresenter.Present(promotion);
    }
}
