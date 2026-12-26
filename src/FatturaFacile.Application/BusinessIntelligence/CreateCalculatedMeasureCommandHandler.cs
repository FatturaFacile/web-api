// <copyright file="CreateCalculatedMeasureCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Creates a calculated measure after checking it against the semantic catalog.</summary>
/// <param name="measures">The calculated measures.</param>
/// <param name="catalog">The semantic catalog.</param>
/// <param name="tenants">The tenant.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateCalculatedMeasureCommandHandler(
    IRepository<BiCalculatedMeasure> measures,
    SemanticCatalog catalog,
    ITenantProvider tenants,
    IMapper mapper)
    : IRequestHandler<CreateCalculatedMeasureCommand, CalculatedMeasureDto>
{
    /// <inheritdoc />
    public Task<CalculatedMeasureDto> Handle(CreateCalculatedMeasureCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CalculatedMeasureDto> HandleCoreAsync(CreateCalculatedMeasureCommand request, CancellationToken cancellationToken)
    {
        var dataset = request.Dataset!;
        var key = request.Key!;
        if (!catalog.Contains(dataset))
        {
            throw RequestValidationException.ForField("dataset", "The selected dataset is invalid.");
        }

        var (source, restricted) = await catalog.ReadableAsync(dataset, cancellationToken).ConfigureAwait(false);
        if (source.Dataset.Measure(key) is not null
            || source.Dataset.Dimension(key) is not null
            || await measures.AnyAsync(m => m.Dataset == dataset && m.Key == key, cancellationToken).ConfigureAwait(false))
        {
            throw BiErrors.MeasureKeyTaken();
        }

        BiFormulas.Validate(request.Formula!, restricted);
        var measure = new BiCalculatedMeasure
        {
            Dataset = dataset,
            Key = key,
            Label = request.Label!.Trim(),
            Formula = request.Formula!.Trim(),
            Unit = request.Unit ?? BiMeasureRules.DefaultUnit,
            Scale = request.Scale ?? BiMeasureRules.DefaultScale,
        };
        measure.AssignTenant(tenants.TenantId);
        await measures.AddAsync(measure, cancellationToken).ConfigureAwait(false);
        return mapper.Map<CalculatedMeasureDto>(measure);
    }
}
