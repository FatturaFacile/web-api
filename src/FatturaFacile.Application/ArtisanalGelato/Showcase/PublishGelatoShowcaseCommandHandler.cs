// <copyright file="PublishGelatoShowcaseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ArtisanalGelato.Ganache;
using FatturaFacile.Application.ArtisanalGelato.Services;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Showcase;

/// <summary>
/// Handles <see cref="PublishGelatoShowcaseCommand"/>.
/// </summary>
/// <param name="recipes">The balanced recipes repository.</param>
/// <param name="activeFlavors">The showcase active flavors repository.</param>
/// <param name="books">The showcase ingredient books repository.</param>
/// <param name="graphLoader">The recipe graph loader.</param>
/// <param name="currentUser">The current user service.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The AutoMapper instance.</param>
public sealed class PublishGelatoShowcaseCommandHandler(
    IRepository<GelatoBalancedRecipe> recipes,
    IRepository<GelatoShowcaseActiveFlavor> activeFlavors,
    IRepository<GelatoShowcaseIngredientBook> books,
    GelatoRecipeGraphLoader graphLoader,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<PublishGelatoShowcaseCommand, GelatoShowcaseBookDto>
{
    private static readonly string[] Locales = ["it", "de", "fr", "en"];

    /// <inheritdoc/>
    public Task<GelatoShowcaseBookDto> Handle(PublishGelatoShowcaseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GelatoShowcaseBookDto> HandleCoreAsync(PublishGelatoShowcaseCommand request, CancellationToken cancellationToken)
    {
        var slots = request.Slots.Value!;
        var seenSlots = new HashSet<int>();
        foreach (var slot in slots)
        {
            if (!seenSlots.Add(slot.SlotNumber!.Value))
            {
                throw ArtisanalGelatoErrors.RuleViolation("A showcase well can hold one flavor only.");
            }
        }

        var pseudoLines = slots.Select(s => new GanacheLineInput(IngredientId: null, s.RecipeId!.Value, 1m)).ToList();
        var (graph, ingredients) = await graphLoader.LoadFullGraphAsync(pseudoLines, selfId: null, cancellationToken).ConfigureAwait(false);

        var explodedBySlot = new Dictionary<int, GelatoExplodedRecipe>(slots.Count);
        foreach (var slot in slots)
        {
            var recipeKey = slot.RecipeId!.Value.ToString();
            explodedBySlot[slot.SlotNumber!.Value] = GelatoRecipeExploder.Explode(recipeKey, graph, ingredients);
        }

        var recipeIds = slots.Select(s => s.RecipeId!.Value).Distinct().ToList();
        var loadedRecipes = (await recipes.ListAsync(r => recipeIds.Contains(r.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(r => r.Id, r => ArtisanalGelatoJson.ReadStringMap(r.NameJson));

        var existingSlots = await activeFlavors.ListAsync(f => f.LocationKey == request.LocationKey, cancellationToken).ConfigureAwait(false);
        foreach (var old in existingSlots)
        {
            activeFlavors.Remove(old);
        }

        foreach (var slot in slots)
        {
            var active = new GelatoShowcaseActiveFlavor
            {
                LocationKey = request.LocationKey,
                SlotNumber = slot.SlotNumber!.Value,
                RecipeId = slot.RecipeId!.Value,
                IsActive = true,
            };
            await activeFlavors.AddAsync(active, cancellationToken).ConfigureAwait(false);
        }

        var previousBooks = await books.ListAsync(b => b.LocationKey == request.LocationKey, cancellationToken).ConfigureAwait(false);
        var nextVersion = 1 + (previousBooks.Count > 0 ? previousBooks.Max(b => b.Version) : 0);
        var jurisdiction = string.IsNullOrWhiteSpace(request.Jurisdiction.Value) ? "IT" : request.Jurisdiction.Value;

        var payload = new Dictionary<string, object>(StringComparer.Ordinal);
        foreach (var locale in Locales)
        {
            var allergenNames = GelatoAllergenCatalog.Names(locale);
            var localizedSlots = new List<Dictionary<string, object?>>(slots.Count);

            foreach (var slot in slots)
            {
                var slotNum = slot.SlotNumber!.Value;
                var recipeId = slot.RecipeId!.Value;
                var data = explodedBySlot[slotNum];
                var recipeNameMap = loadedRecipes.GetValueOrDefault(recipeId);
                var recipeName = recipeNameMap is not null
                    ? recipeNameMap.GetValueOrDefault(locale) ?? recipeNameMap.GetValueOrDefault("en") ?? string.Empty
                    : string.Empty;

                var slotIngredients = data.Ingredients.Select(row =>
                {
                    var node = ingredients[row.IngredientId];
                    var ingName = node.Name.GetValueOrDefault(locale) ?? node.Name.GetValueOrDefault("en") ?? string.Empty;
                    return new Dictionary<string, object?>(StringComparer.Ordinal)
                    {
                        ["ingredient_id"] = row.IngredientId,
                        ["name"] = ingName,
                        ["percent"] = row.Percent,
                        ["allergens"] = node.Allergens,
                    };
                }).ToList();

                var slotAllergens = data.Allergens.Select(code => new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    ["code"] = code,
                    ["name"] = allergenNames.GetValueOrDefault(code) ?? code,
                }).ToList();

                localizedSlots.Add(new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["slot_number"] = slotNum,
                    ["recipe_id"] = recipeId,
                    ["name"] = recipeName,
                    ["ingredients"] = slotIngredients,
                    ["allergens"] = slotAllergens,
                    ["gluten_free"] = data.GlutenFree,
                    ["lactose_free"] = data.LactoseFree,
                    ["vegan"] = data.Vegan,
                    ["defrosted"] = data.Defrosted,
                    ["defrosted_notice"] = data.Defrosted ? GelatoAllergenCatalog.DefrostedNotice(locale) : null,
                });
            }

            payload[locale] = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["locale"] = locale,
                ["jurisdiction"] = jurisdiction,
                ["slots"] = localizedSlots,
            };
        }

        var book = new GelatoShowcaseIngredientBook
        {
            LocationKey = request.LocationKey,
            Jurisdiction = jurisdiction,
            Version = nextVersion,
            PayloadJson = ArtisanalGelatoJson.Serialize(payload),
            PublishedAt = new DateTimeOffset(clock.UtcNow, TimeSpan.Zero),
            PublishedBy = currentUser.UserId,
        };

        await books.AddAsync(book, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return mapper.Map<GelatoShowcaseBookDto>(book);
    }
}
