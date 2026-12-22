// <copyright file="StartGelatoLotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ArtisanalGelato.Services;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// Handles <see cref="StartGelatoLotCommand"/>.
/// </summary>
/// <param name="lots">The lots repository.</param>
/// <param name="consumptions">The lot consumptions repository.</param>
/// <param name="ingredients">The technical ingredients repository.</param>
/// <param name="stockPort">The raw material stock deduction port.</param>
/// <param name="currentUser">The current user service.</param>
/// <param name="clock">The date/time provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The AutoMapper instance.</param>
public sealed class StartGelatoLotCommandHandler(
    IRepository<GelatoPasteurizationChurnLot> lots,
    IRepository<GelatoLotMaterialConsumption> consumptions,
    IRepository<GelatoTechnicalIngredient> ingredients,
    IRawMaterialStockPort stockPort,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<StartGelatoLotCommand, GelatoLotDto>
{
    /// <inheritdoc/>
    public Task<GelatoLotDto> Handle(StartGelatoLotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GelatoLotDto> HandleCoreAsync(StartGelatoLotCommand request, CancellationToken cancellationToken)
    {

        var kind = request.Kind.Value!;
        var parentId = request.ParentLotId.Value;

        if (string.Equals(kind, GelatoLotKinds.Base, StringComparison.Ordinal) && parentId.HasValue)
        {
            throw ArtisanalGelatoErrors.RuleViolation("A base lot cannot have a parent lot.");
        }

        var lines = request.Consumptions.Value ?? [];
        var parentDraw = 0m;

        foreach (var line in lines)
        {
            if (line.SourceLotId is { } sourceLotId)
            {
                if (sourceLotId != parentId)
                {
                    throw ArtisanalGelatoErrors.RuleViolation("Base grams can only be drawn from the parent lot of this lot.");
                }

                parentDraw += line.Grams;
            }
        }

        if (parentId is { } pid)
        {
            await AssertParentUsableAsync(pid, parentDraw, cancellationToken).ConfigureAwait(false);
        }

        var prefix = string.Equals(kind, GelatoLotKinds.Base, StringComparison.Ordinal) ? "BASE" : "FLV";
        var utcNow = clock.UtcNow;
        var lot = new GelatoPasteurizationChurnLot
        {
            LotCode = string.IsNullOrWhiteSpace(request.LotCode.Value)
                ? GelatoCodeGenerator.Generate(prefix, utcNow)
                : request.LotCode.Value.Trim(),
            Kind = kind,
            Method = string.IsNullOrWhiteSpace(request.Method.Value) ? GelatoLotMethods.Direct : request.Method.Value,
            RecipeId = request.RecipeId.Value,
            ParentLotId = parentId,
            Status = GelatoLotStatuses.InProgress,
            OperatorId = currentUser.UserId,
            Equipment = request.Equipment.Value,
            MixWeightGrams = request.MixWeightGrams.Value ?? 0m,
            MixVolumeLiters = request.MixVolumeLiters.Value ?? 0m,
            StartedAt = utcNow,
        };

        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

        await lots.AddAsync(lot, cancellationToken).ConfigureAwait(false);

        foreach (var line in lines)
        {
            var consumption = new GelatoLotMaterialConsumption
            {
                LotId = lot.Id,
                IngredientId = line.IngredientId,
                SourceLotId = line.SourceLotId,
                RawLotCode = line.RawLotCode,
                Grams = line.Grams,
            };
            await consumptions.AddAsync(consumption, cancellationToken).ConfigureAwait(false);
        }

        await DeductRawMaterialsAsync(lot, lines, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);

        return mapper.Map<GelatoLotDto>(lot);
    }

    private async Task AssertParentUsableAsync(Guid parentId, decimal draw, CancellationToken cancellationToken)
    {
        var parent = await lots.GetByIdAsync(parentId, cancellationToken).ConfigureAwait(false)
            ?? throw ArtisanalGelatoErrors.RuleViolation("Unknown parent lot.");

        if (!string.Equals(parent.Status, GelatoLotStatuses.Completed, StringComparison.Ordinal) || parent.HaccpPassed != true)
        {
            throw ArtisanalGelatoErrors.RuleViolation("The parent base lot must be completed with a passed HACCP curve.");
        }

        var existingDraws = await consumptions.ListAsync(c => c.SourceLotId == parentId, cancellationToken).ConfigureAwait(false);
        var used = existingDraws.Sum(c => c.Grams);
        var available = (parent.YieldGrams ?? 0m) - used;

        if (draw > available + 0.0005m)
        {
            throw ArtisanalGelatoErrors.ParentLotInsufficientGrams(available);
        }
    }

    private async Task DeductRawMaterialsAsync(
        GelatoPasteurizationChurnLot lot,
        IReadOnlyList<GelatoLotConsumptionInput> lines,
        CancellationToken cancellationToken)
    {
        var ingredientLines = lines.Where(l => l.IngredientId.HasValue).ToList();
        if (ingredientLines.Count == 0)
        {
            return;
        }

        var ingredientIds = ingredientLines.Select(l => l.IngredientId!.Value).Distinct().ToArray();
        var ingredientMap = (await ingredients.ListAsync(i => ingredientIds.Contains(i.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(i => i.Id);

        var totals = new Dictionary<(Guid IngredientId, string RawLot), (Guid StockItemId, string? RawLotCode, decimal Units)>();

        foreach (var line in ingredientLines)
        {
            var ingId = line.IngredientId!.Value;
            if (!ingredientMap.TryGetValue(ingId, out var ingredient) || ingredient.StockItemId is not { } stockItemId)
            {
                continue;
            }

            var rawLot = string.IsNullOrWhiteSpace(line.RawLotCode) ? null : line.RawLotCode;
            var key = (ingId, rawLot ?? string.Empty);
            var unitGrams = Math.Max(ingredient.StockUnitGrams, 0.001m);
            var units = line.Grams / unitGrams;

            if (totals.TryGetValue(key, out var existing))
            {
                totals[key] = (stockItemId, rawLot, existing.Units + units);
            }
            else
            {
                totals[key] = (stockItemId, rawLot, units);
            }
        }

        foreach (var (stockItemId, rawLotCode, units) in totals.Values)
        {
            if (units > 0m)
            {
                await stockPort.IssueAsync(
                    stockItemId,
                    units,
                    rawLotCode,
                    lot.Id,
                    lot.OperatorId,
                    cancellationToken).ConfigureAwait(false);
            }
        }
    }
}
