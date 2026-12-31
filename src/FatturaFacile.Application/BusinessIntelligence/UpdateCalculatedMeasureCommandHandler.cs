// <copyright file="UpdateCalculatedMeasureCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Changes a calculated measure.</summary>
/// <param name="measures">The calculated measures.</param>
/// <param name="catalog">The semantic catalog.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateCalculatedMeasureCommandHandler(IRepository<BiCalculatedMeasure> measures, SemanticCatalog catalog, IMapper mapper)
    : IRequestHandler<UpdateCalculatedMeasureCommand, CalculatedMeasureDto>
{
    /// <inheritdoc />
    public Task<CalculatedMeasureDto> Handle(UpdateCalculatedMeasureCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CalculatedMeasureDto> HandleCoreAsync(UpdateCalculatedMeasureCommand request, CancellationToken cancellationToken)
    {
        var measure = await measures.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.CalculatedMeasureNotFound();
        var (_, restricted) = await catalog.ReadableAsync(measure.Dataset, cancellationToken).ConfigureAwait(false);
        if (request.Formula.HasValue)
        {
            BiFormulas.Validate(request.Formula.Value!, restricted);
            measure.Formula = request.Formula.Value!.Trim();
        }

        if (request.Label.HasValue)
        {
            measure.Label = request.Label.Value!.Trim();
        }

        if (request.Unit.HasValue)
        {
            measure.Unit = request.Unit.Value!;
        }

        if (request.Scale.HasValue)
        {
            measure.Scale = request.Scale.Value!.Value;
        }

        measures.Update(measure);
        return mapper.Map<CalculatedMeasureDto>(measure);
    }
}
