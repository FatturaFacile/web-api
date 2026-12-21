// <copyright file="SaveGelatoIngredientCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Ingredients;

/// <summary>
/// Handles <see cref="SaveGelatoIngredientCommand"/>.
/// </summary>
/// <param name="ingredients">The technical ingredients repository.</param>
/// <param name="stockItems">The inventory stock items repository.</param>
/// <param name="tenantProvider">The active tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The AutoMapper instance.</param>
public sealed class SaveGelatoIngredientCommandHandler(
    IRepository<GelatoTechnicalIngredient> ingredients,
    IRepository<StockItem> stockItems,
    ITenantProvider tenantProvider,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SaveGelatoIngredientCommand, GelatoIngredientDto>
{
    /// <inheritdoc/>
    public Task<GelatoIngredientDto> Handle(SaveGelatoIngredientCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(GelatoTechnicalIngredient entity, SaveGelatoIngredientCommand request)
    {
        var nameMap = request.Name.Value!
            .Where(kvp => kvp.Value is not null)
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value!, StringComparer.Ordinal);

        var totalSolids = request.TotalSolidsPercent.Value ?? 0m;
        var water = request.WaterPercent.Value ?? Math.Max(0m, 100m - totalSolids);

        entity.Code = request.Code.Value!.Trim();
        entity.NameJson = ArtisanalGelatoJson.Serialize(nameMap);
        entity.Category = request.Category.Value!.Trim();
        entity.Pod = request.Pod.Value ?? 0m;
        entity.Pac = request.Pac.Value ?? 0m;
        entity.MilkFatPercent = request.MilkFatPercent.Value ?? 0m;
        entity.OtherFatPercent = request.OtherFatPercent.Value ?? 0m;
        entity.SlngPercent = request.SlngPercent.Value ?? 0m;
        entity.TotalSolidsPercent = totalSolids;
        entity.WaterPercent = water;
        entity.SugarPercent = request.SugarPercent.Value ?? 0m;
        entity.SoluteClass = string.IsNullOrWhiteSpace(request.SoluteClass.Value) ? GelatoSoluteClasses.None : request.SoluteClass.Value;
        entity.FiberPercent = request.FiberPercent.Value ?? 0m;
        entity.ProteinPercent = request.ProteinPercent.Value ?? 0m;
        entity.KcalPer100g = request.KcalPer100g.Value ?? 0m;
        entity.CostPerKg = request.CostPerKg.Value ?? 0m;
        entity.Brix = request.Brix.Value;
        entity.CocoaButterPercent = request.CocoaButterPercent.Value;
        entity.CocoaMassPercent = request.CocoaMassPercent.Value;
        entity.AllergensJson = ArtisanalGelatoJson.Serialize(request.Allergens.Value ?? []);
        entity.IsVegan = request.IsVegan.Value ?? true;
        entity.IsDefrosted = request.IsDefrosted.Value ?? false;
        entity.IsActive = request.IsActive.Value ?? true;
        entity.StockItemId = request.StockItemId.Value;
        entity.StockUnitGrams = request.StockUnitGrams.Value ?? 1000m;
    }

    private async Task<GelatoIngredientDto> HandleCoreAsync(SaveGelatoIngredientCommand request, CancellationToken cancellationToken)
    {
        var code = request.Code.Value!.Trim();
        var tenantId = tenantProvider.TenantId;
        var existingId = request.Id;

        var duplicates = await ingredients.ListAsync(
            i => i.TenantId == tenantId && i.Code == code && (existingId == null || i.Id != existingId.Value),
            cancellationToken).ConfigureAwait(false);
        if (duplicates.Count > 0)
        {
            throw ArtisanalGelatoErrors.IngredientCodeTaken();
        }

        if (request.StockItemId.Value is { } stockItemId)
        {
            _ = await stockItems.GetByIdAsync(stockItemId, cancellationToken).ConfigureAwait(false)
                ?? throw ArtisanalGelatoErrors.StockItemNotFound();
        }

        GelatoTechnicalIngredient entity;
        if (existingId is { } id)
        {
            entity = await ingredients.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw ArtisanalGelatoErrors.IngredientNotFound();

            if (entity.TenantId is null)
            {
                throw ArtisanalGelatoErrors.IngredientNotFound();
            }

            Apply(entity, request);
            ingredients.Update(entity);
        }
        else
        {
            entity = new GelatoTechnicalIngredient();
            Apply(entity, request);
            await ingredients.AddAsync(entity, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<GelatoIngredientDto>(entity);
    }
}
