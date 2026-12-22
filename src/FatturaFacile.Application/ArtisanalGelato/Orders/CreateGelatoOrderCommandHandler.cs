// <copyright file="CreateGelatoOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Orders;

/// <summary>
/// Handles <see cref="CreateGelatoOrderCommand"/>.
/// </summary>
/// <param name="orders">The orders repository.</param>
/// <param name="recipes">The balanced recipes repository.</param>
/// <param name="clock">The date/time provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The AutoMapper instance.</param>
public sealed class CreateGelatoOrderCommandHandler(
    IRepository<GelatoOrder> orders,
    IRepository<GelatoBalancedRecipe> recipes,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CreateGelatoOrderCommand, GelatoOrderDto>
{
    /// <inheritdoc/>
    public Task<GelatoOrderDto> Handle(CreateGelatoOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GelatoOrderDto> HandleCoreAsync(CreateGelatoOrderCommand request, CancellationToken cancellationToken)
    {

        var components = request.Components.Value!;
        var recipeIds = components.Where(c => c.RecipeId.HasValue).Select(c => c.RecipeId!.Value).Distinct().ToArray();
        var recipeMap = recipeIds.Length == 0
            ? []
            : (await recipes.ListAsync(r => recipeIds.Contains(r.Id), cancellationToken).ConfigureAwait(false))
                .ToDictionary(r => r.Id);

        var cost = 0m;
        foreach (var component in components)
        {
            if (component.RecipeId is { } recipeId)
            {
                if (!recipeMap.TryGetValue(recipeId, out var recipe))
                {
                    throw ArtisanalGelatoErrors.RecipeNotFound();
                }

                cost += recipe.FoodCostPerKg * (component.Grams ?? 0m) / 1000m;
            }
            else
            {
                cost += (component.UnitCost ?? 0m) * (component.Quantity ?? 1m);
            }
        }

        var order = new GelatoOrder
        {
            OrderNumber = GelatoCodeGenerator.Generate("GO", clock.UtcNow),
            Kind = request.Kind.Value!,
            CustomerName = request.CustomerName.Value!.Trim(),
            CustomerPhone = request.CustomerPhone.Value,
            ComponentsJson = ArtisanalGelatoJson.Serialize(components),
            TotalPrice = request.TotalPrice.Value!.Value,
            ComponentCost = GelatoMath.Round(cost, 2),
            Status = GelatoOrderStatuses.PreOrder,
            PickupAt = request.PickupAt.Value,
            Notes = request.Notes.Value,
        };

        await orders.AddAsync(order, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<GelatoOrderDto>(order);
    }
}
