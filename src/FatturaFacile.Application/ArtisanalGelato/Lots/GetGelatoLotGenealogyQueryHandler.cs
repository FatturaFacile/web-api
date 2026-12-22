// <copyright file="GetGelatoLotGenealogyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// Handles <see cref="GetGelatoLotGenealogyQuery"/>.
/// </summary>
/// <param name="lots">The lots repository.</param>
/// <param name="consumptions">The lot consumptions repository.</param>
public sealed class GetGelatoLotGenealogyQueryHandler(
    IRepository<GelatoPasteurizationChurnLot> lots,
    IRepository<GelatoLotMaterialConsumption> consumptions)
    : IRequestHandler<GetGelatoLotGenealogyQuery, GelatoLotGenealogyDto>
{
    private const int MaxDepth = 10;

    /// <inheritdoc/>
    public Task<GelatoLotGenealogyDto> Handle(GetGelatoLotGenealogyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static List<GelatoLotGenealogyNodeDto> BuildAncestors(
        GelatoPasteurizationChurnLot current,
        Dictionary<Guid, GelatoPasteurizationChurnLot> allLots,
        Dictionary<Guid, List<GelatoLotMaterialConsumption>> allConsumptions)
    {
        var chain = new List<GelatoLotGenealogyNodeDto>();
        var guard = 0;

        while (current.ParentLotId is { } parentId && guard++ < MaxDepth)
        {
            if (!allLots.TryGetValue(parentId, out var parent))
            {
                break;
            }

            chain.Add(BuildNode(parent, allConsumptions, descendants: null));
            current = parent;
        }

        return chain;
    }

    private static List<GelatoLotGenealogyNodeDto> BuildDescendants(
        Guid lotId,
        Dictionary<Guid, List<GelatoPasteurizationChurnLot>> childrenByParent,
        Dictionary<Guid, List<GelatoLotMaterialConsumption>> allConsumptions,
        int depth)
    {
        var result = new List<GelatoLotGenealogyNodeDto>();
        if (depth <= MaxDepth && childrenByParent.TryGetValue(lotId, out var children))
        {
            foreach (var child in children)
            {
                result.Add(BuildNode(
                    child,
                    allConsumptions,
                    BuildDescendants(child.Id, childrenByParent, allConsumptions, depth + 1)));
            }
        }

        return result;
    }

    private static GelatoLotGenealogyNodeDto BuildNode(
        GelatoPasteurizationChurnLot lot,
        Dictionary<Guid, List<GelatoLotMaterialConsumption>> allConsumptions,
        IReadOnlyList<GelatoLotGenealogyNodeDto>? descendants)
    {
        var lines = allConsumptions.TryGetValue(lot.Id, out var list)
            ? list.ConvertAll(c => new GelatoLotConsumptionDto(c.IngredientId, c.SourceLotId, c.RawLotCode, c.Grams))
            : [];

        return new GelatoLotGenealogyNodeDto
        {
            Id = lot.Id,
            LotCode = lot.LotCode,
            Kind = lot.Kind,
            Status = lot.Status,
            RecipeId = lot.RecipeId,
            YieldGrams = lot.YieldGrams,
            Consumptions = lines,
            Descendants = descendants,
        };
    }

    private async Task<GelatoLotGenealogyDto> HandleCoreAsync(GetGelatoLotGenealogyQuery request, CancellationToken cancellationToken)
    {
        var target = await lots.GetByIdAsync(request.LotId, cancellationToken).ConfigureAwait(false)
            ?? throw ArtisanalGelatoErrors.LotNotFound();

        var allLots = (await lots.ListAsync(_ => true, cancellationToken).ConfigureAwait(false))
            .ToDictionary(l => l.Id);

        var allConsumptions = (await consumptions.ListAsync(_ => true, cancellationToken).ConfigureAwait(false))
            .GroupBy(c => c.LotId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var childrenByParent = allLots.Values
            .Where(l => l.ParentLotId.HasValue)
            .GroupBy(l => l.ParentLotId!.Value)
            .ToDictionary(g => g.Key, g => g.ToList());

        var lotNode = BuildNode(target, allConsumptions, descendants: null);
        var ancestors = BuildAncestors(target, allLots, allConsumptions);
        var descendants = BuildDescendants(target.Id, childrenByParent, allConsumptions, depth: 0);

        return new GelatoLotGenealogyDto(lotNode, ancestors, descendants);
    }
}
