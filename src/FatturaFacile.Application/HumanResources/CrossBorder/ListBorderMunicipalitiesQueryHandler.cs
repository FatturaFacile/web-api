// <copyright file="ListBorderMunicipalitiesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>Handles <see cref="ListBorderMunicipalitiesQuery"/>.</summary>
/// <param name="municipalities">The municipalities dependency.</param>
/// <param name="mapper">The mapper dependency.</param>
public sealed class ListBorderMunicipalitiesQueryHandler(IRepository<BorderMunicipality> municipalities, IMapper mapper) : IRequestHandler<ListBorderMunicipalitiesQuery, IReadOnlyList<BorderMunicipalityDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<BorderMunicipalityDto>> Handle(ListBorderMunicipalitiesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = municipalities.Query();
        if (request.Search?.Trim().ToLowerInvariant() is { Length: > 0 } term)
        {
            query = Search(query, term);
        }

        var found = query.OrderBy(x => x.MunicipalityName).Take(50).ToList();
        return Task.FromResult<IReadOnlyList<BorderMunicipalityDto>>([.. found.Select(mapper.Map<BorderMunicipalityDto>)]);
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL by EF Core.")]
    [SuppressMessage("Globalization", "CA1862:Use the StringComparison method overloads to perform case-insensitive string comparisons", Justification = "The expression is translated to SQL by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private static IQueryable<BorderMunicipality> Search(IQueryable<BorderMunicipality> query, string term) =>
        query.Where(x => x.MunicipalityName.ToLower().Contains(term) || x.IstatCode.ToLower().Contains(term));
}
