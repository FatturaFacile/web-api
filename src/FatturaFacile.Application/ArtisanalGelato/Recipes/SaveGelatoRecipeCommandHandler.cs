// <copyright file="SaveGelatoRecipeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Handles <see cref="SaveGelatoRecipeCommand"/>.
/// </summary>
/// <param name="saver">The recipe persistence service.</param>
public sealed class SaveGelatoRecipeCommandHandler(GelatoRecipeSaver saver)
    : IRequestHandler<SaveGelatoRecipeCommand, GelatoRecipeDto>
{
    /// <inheritdoc/>
    public Task<GelatoRecipeDto> Handle(SaveGelatoRecipeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var nameMap = request.Name.Value!
            .Where(kvp => kvp.Value is not null)
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value!, StringComparer.Ordinal);

        return saver.SaveAsync(
            new GelatoRecipeSaveInput(
                request.Id,
                request.Code.Value!,
                nameMap,
                request.Category.Value!,
                request.Kind.Value!,
                request.BatchWeightGrams.Value,
                request.ServingPortionGrams.Value,
                request.TubWeightGrams.Value,
                request.OverrunPercent.Value,
                request.IsDefrosted.Value,
                request.Lines.Value!),
            cancellationToken);
    }
}
