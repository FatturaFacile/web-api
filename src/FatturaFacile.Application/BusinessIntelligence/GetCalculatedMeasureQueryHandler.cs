// <copyright file="GetCalculatedMeasureQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Reads one calculated measure.</summary>
/// <param name="measures">The calculated measures.</param>
/// <param name="catalog">The semantic catalog.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetCalculatedMeasureQueryHandler(IRepository<BiCalculatedMeasure> measures, SemanticCatalog catalog, IMapper mapper)
    : IRequestHandler<GetCalculatedMeasureQuery, CalculatedMeasureDto>
{
    /// <inheritdoc />
    public Task<CalculatedMeasureDto> Handle(GetCalculatedMeasureQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CalculatedMeasureDto> HandleCoreAsync(GetCalculatedMeasureQuery request, CancellationToken cancellationToken)
    {
        var measure = await measures.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.CalculatedMeasureNotFound();
        _ = await catalog.ReadableAsync(measure.Dataset, cancellationToken).ConfigureAwait(false);
        return mapper.Map<CalculatedMeasureDto>(measure);
    }
}
