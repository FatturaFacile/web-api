// <copyright file="SaveGanacheSpecCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ArtisanalGelato.Services;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Ganache;

/// <summary>
/// Handles <see cref="SaveGanacheSpecCommand"/>.
/// </summary>
/// <param name="recipes">The balanced recipes repository.</param>
/// <param name="recipeLines">The recipe lines repository.</param>
/// <param name="specs">The ganache specs repository.</param>
/// <param name="graphLoader">The recipe graph loader.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The AutoMapper instance.</param>
public sealed class SaveGanacheSpecCommandHandler(
    IRepository<GelatoBalancedRecipe> recipes,
    IRepository<GelatoRecipeLine> recipeLines,
    IRepository<GelatoChocolateGanacheSpec> specs,
    GelatoRecipeGraphLoader graphLoader,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SaveGanacheSpecCommand, GelatoSaveGanacheSpecResultDto>
{
    /// <inheritdoc/>
    public Task<GelatoSaveGanacheSpecResultDto> Handle(SaveGanacheSpecCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static GelatoTemperingValidationDto ValidateTempering(string chocolateType, GanacheTemperingInput measured)
    {
        var reference = GelatoTemperingCurveCatalog.Curve(chocolateType);
        var stages = new Dictionary<string, GelatoTemperingStageValidationDto>(StringComparer.Ordinal);
        var valid = true;

        var measuredMap = new Dictionary<string, decimal>(StringComparer.Ordinal)
        {
            ["melt"] = measured.Melt!.Value,
            ["cool"] = measured.Cool!.Value,
            ["work"] = measured.Work!.Value,
        };

        foreach (var (stage, range) in reference)
        {
            var value = measuredMap[stage];
            var ok = value >= range[0] && value <= range[1];
            valid = valid && ok;
            stages[stage] = new GelatoTemperingStageValidationDto
            {
                Value = value,
                Min = range[0],
                Max = range[1],
                Ok = ok,
            };
        }

        return new GelatoTemperingValidationDto
        {
            Valid = valid,
            Stages = stages,
        };
    }

    private async Task<GelatoSaveGanacheSpecResultDto> HandleCoreAsync(SaveGanacheSpecCommand request, CancellationToken cancellationToken)
    {
        var recipe = await recipes.GetByIdAsync(request.RecipeId, cancellationToken).ConfigureAwait(false)
            ?? throw ArtisanalGelatoErrors.RecipeNotFound();

        var lines = (await recipeLines.ListAsync(l => l.RecipeId == recipe.Id, cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.Position)
            .Select(l => new GanacheLineInput(l.IngredientId, l.SubRecipeId, l.Grams))
            .ToList();

        var engineLines = await graphLoader.LoadEngineLinesAsync(lines, recipe.Id, cancellationToken).ConfigureAwait(false);
        var calculation = GanacheWaterActivityCalculator.Calculate(engineLines);

        var chocolateType = string.IsNullOrWhiteSpace(request.ChocolateType.Value)
            ? GelatoChocolateTypes.Dark
            : request.ChocolateType.Value;
        var referenceCurve = GelatoTemperingCurveCatalog.Curve(chocolateType);
        var validation = request.Tempering.Value is { } measured
            ? ValidateTempering(chocolateType, measured)
            : null;

        var existingList = await specs.ListAsync(s => s.RecipeId == recipe.Id, cancellationToken).ConfigureAwait(false);
        var existing = existingList.Count > 0 ? existingList[0] : null;
        GelatoChocolateGanacheSpec spec;
        if (existing is null)
        {
            spec = new GelatoChocolateGanacheSpec { RecipeId = recipe.Id };
            await specs.AddAsync(spec, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            spec = existing;
            specs.Update(spec);
        }

        spec.ChocolateType = chocolateType;
        spec.CocoaButterPercent = request.CocoaButterPercent.Value ?? 0m;
        spec.CocoaMassPercent = request.CocoaMassPercent.Value ?? 0m;
        spec.WaterPercent = calculation.WaterPercent;
        spec.WaterActivity = calculation.WaterActivity;
        spec.ShelfLifeDays = calculation.ShelfLifeDays;
        spec.RiskBand = calculation.RiskBand;
        spec.TemperingCurveJson = ArtisanalGelatoJson.Serialize(new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["reference"] = referenceCurve,
            ["measured"] = request.Tempering.Value is null
                ? null
                : new Dictionary<string, decimal?>(StringComparer.Ordinal)
                {
                    ["melt"] = request.Tempering.Value.Melt,
                    ["cool"] = request.Tempering.Value.Cool,
                    ["work"] = request.Tempering.Value.Work,
                },
            ["validation"] = validation,
        });

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new GelatoSaveGanacheSpecResultDto
        {
            Spec = mapper.Map<GelatoGanacheSpecDto>(spec),
            Calculation = calculation,
            Tempering = validation,
        };
    }
}
